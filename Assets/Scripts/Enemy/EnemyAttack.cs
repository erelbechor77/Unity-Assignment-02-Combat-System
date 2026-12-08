using System.Collections;
using UnityEngine;

// The enemy's attack: punches, waits 2 seconds, and repeats while the player is in range.
// The damage itself comes from the fist PunchHitbox, which the Punch animation turns on.
public class EnemyAttack : MonoBehaviour
{
    [SerializeField] private float timeBetweenAttacks = 2f;    // seconds between two attacks
    [SerializeField] private Animator animator;                // on the "Visual" child
    [SerializeField] private Collider2D punchHitboxCollider;   // the fist collider (Visual / PunchHitbox)

    private Coroutine attackCoroutine;   // the running AttackLoop, so it can be stopped
    private float attackCooldown;        // seconds left until the enemy may attack again
    private bool isPunching;             // true while the Punch animation plays

    private void Awake()
    {
        if (animator == null || punchHitboxCollider == null)
        {
            Debug.LogError("EnemyAttack: Animator or Punch Hitbox Collider is not assigned in the Inspector.", this);
            enabled = false;
            return;
        }

        timeBetweenAttacks = UtilityFunctions.NotNegative(timeBetweenAttacks, "Time Between Attacks", this);
    }

    // Counts the cooldown down (a timer with Time.deltaTime, as shown in class).
    private void Update()
    {
        if (attackCooldown > 0f)
            attackCooldown -= Time.deltaTime;
    }

    // True while a punch is playing - the enemy finishes it before doing anything else.
    public bool IsPunching()
    {
        return isPunching;
    }

    // Starts the attack coroutine once (it keeps running while the player is in range).
    public void StartAttacking()
    {
        if (enabled && attackCoroutine == null)
            attackCoroutine = StartCoroutine(AttackLoop());
    }

    // Cancels the attack coroutine (player left the range, enemy got hurt or died, or game over).
    public void StopAttacking()
    {
        isPunching = false;
        if (punchHitboxCollider != null)
            punchHitboxCollider.enabled = false;

        if (attackCoroutine == null)
            return;

        StopCoroutine(attackCoroutine);
        attackCoroutine = null;
    }

    // Getting hurt resets the timer: the next attack waits the full time again.
    public void ResetCooldown()
    {
        attackCooldown = timeBetweenAttacks;
    }

    // Punches, waits the cooldown, and repeats. If the cooldown is still running, it waits first.
    private IEnumerator AttackLoop()
    {
        while (true)
        {
            UtilityFunctions.PlayAnimation(animator, AnimationNames.IdleState);
            while (attackCooldown > 0f)
                yield return null;

            isPunching = true;
            UtilityFunctions.PlayAnimation(animator, AnimationNames.PunchState, true);
            yield return null;   // wait one frame so the animator enters the Punch state

            while (!UtilityFunctions.IsAnimationFinished(animator, AnimationNames.PunchState))
                yield return null;

            isPunching = false;
            punchHitboxCollider.enabled = false;
            ResetCooldown();
        }
    }
}
