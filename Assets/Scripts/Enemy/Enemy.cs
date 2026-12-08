using System.Collections;
using UnityEngine;

// Enemy: chases the player, attacks while the player is in range (EnemyAttack),
// gets hurt, dies and stays on the ground (then blinks and disappears - bonus).
// The Normal / Strong types are Prefab Variants of Enemy_Base: Strong only changes the fist damage and the color.
public class Enemy : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 2.5f;          // chasing speed (units per second)

    [SerializeField] private EnemyAttack attack;              // the attack (on this GameObject)
    [SerializeField] private Animator animator;               // on the "Visual" child
    [SerializeField] private SpriteRenderer spriteRenderer;   // on the "Visual" child
    [SerializeField] private GameObject healthBarObject;      // hidden when the enemy dies
    [SerializeField] private DamageFlash damageFlash;         // short flash when hit

    // Bonus: after dying, stay on the ground, then blink for 1 second and disappear
    [SerializeField] private bool blinkAfterDeath = true;
    [SerializeField] private float timeOnGroundBeforeBlink = 1f;   // seconds lying on the ground first
    [SerializeField] private float blinkDuration = 1f;             // how long it blinks
    [SerializeField] private float blinkInterval = 0.1f;           // seconds between each on / off

    private Rigidbody2D rb;
    private Health health;
    private Transform playerTransform;

    private bool isPlayerInRange;        // set by EnemyAttackRange
    private bool isHurt;                 // true while the Hurt animation plays - no attacking
    private bool hurtStartedThisFrame;   // the animator switches to Hurt only on the next frame
    private Vector2 moveDirection = Vector2.zero;   // read in Update, applied in FixedUpdate

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        health = GetComponent<Health>();

        ValidateReferences();
        ValidateValues();
    }

    private void Start()
    {
        FindPlayer();
    }

    // Null checks on the references.
    private void ValidateReferences()
    {
        if (rb == null || health == null || attack == null || animator == null || spriteRenderer == null)
        {
            Debug.LogError("Enemy: Rigidbody2D, Health, Enemy Attack, Animator or Sprite Renderer is missing.", this);
            enabled = false;
            return;
        }

        if (healthBarObject == null || damageFlash == null)
            Debug.LogWarning("Enemy: Health Bar Object or Damage Flash is not assigned in the Inspector.", this);
    }

    // Range checks on the values from the Inspector.
    private void ValidateValues()
    {
        moveSpeed = UtilityFunctions.NotNegative(moveSpeed, "Move Speed", this);
        timeOnGroundBeforeBlink = UtilityFunctions.NotNegative(timeOnGroundBeforeBlink, "Time On Ground Before Blink", this);
        blinkDuration = UtilityFunctions.NotNegative(blinkDuration, "Blink Duration", this);

        if (blinkAfterDeath && blinkInterval <= 0f)
        {
            Debug.LogWarning("Enemy: Blink Interval must be above 0. Blinking is turned off.", this);
            blinkAfterDeath = false;
        }
    }

    // Reference in run-time: the enemy is spawned from a prefab, so it finds the player by tag once.
    private void FindPlayer()
    {
        GameObject playerObject = GameObject.FindGameObjectWithTag(Tags.Player);
        if (playerObject == null)
        {
            Debug.LogError("Enemy: no GameObject with the Player tag in the scene.", this);
            enabled = false;
            return;
        }

        playerTransform = playerObject.transform;
    }

    // Decides what the enemy does this frame:
    // nothing (dead / game over), wait (hurt / finishing a punch), attack (player in range) or chase.
    private void Update()
    {
        moveDirection = Vector2.zero;

        if (health.IsDead() || playerTransform == null)
            return;

        if (GameManager.IsGameOver())
        {
            // let a punch that already started finish its animation, then stand idle
            if (attack.IsPunching())
                return;

            attack.StopAttacking();
            UtilityFunctions.PlayAnimation(animator, AnimationNames.IdleState);
            return;
        }

        if (isHurt)
        {
            UpdateHurt();
            return;
        }

        if (attack.IsPunching())
            return;

        if (isPlayerInRange)
        {
            FacePlayer();
            attack.StartAttacking();
        }
        else
        {
            attack.StopAttacking();
            ChasePlayer();
        }
    }

    private void FixedUpdate()
    {
        if (moveDirection != Vector2.zero)
            rb.MovePosition(rb.position + Time.fixedDeltaTime * moveSpeed * moveDirection);
    }

    // Called by EnemyAttackRange (OnTriggerEnter2D / OnTriggerExit2D).
    public void SetPlayerInRange(bool inRange)
    {
        isPlayerInRange = inRange;
    }

    // Called by the player's PunchHitbox.
    public void TakeHit(int damage)
    {
        if (!enabled || health == null || attack == null || health.IsDead() || GameManager.IsGameOver())
            return;

        health.TakeDamage(damage);

        if (damageFlash != null)
            damageFlash.Flash();

        // getting hurt cancels the attack coroutine and resets its timer
        attack.StopAttacking();
        attack.ResetCooldown();

        if (health.IsDead())
        {
            Die();
            return;
        }

        isHurt = true;
        hurtStartedThisFrame = true;
        UtilityFunctions.PlayAnimation(animator, AnimationNames.HurtState, true);
    }

    // Moves toward the player on the X axis. While not attacking / hurt / dying the enemy plays Idle.
    private void ChasePlayer()
    {
        moveDirection = new Vector2(GetDirectionToPlayer(), 0f);

        FacePlayer();
        UtilityFunctions.PlayAnimation(animator, AnimationNames.IdleState);
    }

    // -1 when the player is on the left, 1 when on the right.
    private float GetDirectionToPlayer()
    {
        return Mathf.Sign(playerTransform.position.x - transform.position.x);
    }

    // Turns the enemy (and its fist hitbox) toward the player.
    private void FacePlayer()
    {
        UtilityFunctions.FaceDirection(transform, GetDirectionToPlayer());
    }

    // The enemy stays hurt until the Hurt animation ends; then the 2-second wait starts again.
    private void UpdateHurt()
    {
        if (hurtStartedThisFrame)
        {
            hurtStartedThisFrame = false;
            return;
        }

        if (UtilityFunctions.IsAnimationFinished(animator, AnimationNames.HurtState))
        {
            isHurt = false;
            attack.ResetCooldown();
        }
    }

    // Plays the Die animation (falls and stays on the ground) and tells the GameManager the player won.
    private void Die()
    {
        isHurt = false;
        moveDirection = Vector2.zero;
        attack.StopAttacking();

        if (healthBarObject != null)
            healthBarObject.SetActive(false);

        UtilityFunctions.PlayAnimation(animator, AnimationNames.DieState, true);

        if (GameManager.Instance != null)
            GameManager.Instance.PlayerWon();

        if (blinkAfterDeath)
            StartCoroutine(BlinkAndDisappear());
    }

    // Bonus: after the die animation, stay on the ground for a moment, blink for 1 second and disappear.
    private IEnumerator BlinkAndDisappear()
    {
        // wait until the animator is really in the Die state, then until the animation ends
        yield return null;
        yield return null;

        while (!UtilityFunctions.IsAnimationFinished(animator, AnimationNames.DieState))
            yield return null;

        yield return new WaitForSeconds(timeOnGroundBeforeBlink);

        float elapsed = 0f;
        while (elapsed < blinkDuration)
        {
            spriteRenderer.enabled = !spriteRenderer.enabled;
            yield return new WaitForSeconds(blinkInterval);
            elapsed += blinkInterval;
        }

        Destroy(gameObject);
    }
}
