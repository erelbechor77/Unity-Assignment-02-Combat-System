using System.Collections;
using UnityEngine;

// Enemy: chases the player, attacks every few seconds while the player is in range,
// gets hurt, dies and stays on the ground (then blinks and disappears - bonus).
// The Normal / Strong types are Prefab Variants that only change Attack Damage and the color.
public class Enemy : MonoBehaviour
{
    // Movement and attack (the Strong variant overrides Attack Damage to 60)
    [SerializeField] private float moveSpeed = 2.5f;          // chasing speed (units per second)
    [SerializeField] private int attackDamage = 30;           // damage of one punch
    [SerializeField] private float timeBetweenAttacks = 2f;   // seconds between two attacks

    [SerializeField] private Animator animator;               // on the "Visual" child
    [SerializeField] private SpriteRenderer spriteRenderer;   // on the "Visual" child

    // Bonus: after dying, stay on the ground, then blink for 1 second and disappear
    [SerializeField] private bool blinkAfterDeath = true;
    [SerializeField] private float timeOnGroundBeforeBlink = 1f;   // seconds lying on the ground first
    [SerializeField] private float blinkDuration = 1f;             // how long it blinks
    [SerializeField] private float blinkInterval = 0.1f;           // seconds between each on / off

    private Rigidbody2D rb;
    private Health health;
    private Transform playerTransform;

    private bool isPlayerInRange;   // set by EnemyAttackRange
    private bool isHurt;            // true while the Hurt animation plays - no attacking
    private bool waitBeforeNextAttack;   // true after an attack or after getting hurt: wait the full time first
    private Coroutine attackCoroutine;              // the running AttackLoop, so it can be stopped
    private Vector2 moveDirection = Vector2.zero;   // read in Update, applied in FixedUpdate
    private float originalScaleX;                   // flipping the scale turns the enemy left / right

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        health = GetComponent<Health>();
        originalScaleX = Mathf.Abs(transform.localScale.x);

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
        if (rb == null || health == null || animator == null || spriteRenderer == null)
        {
            Debug.LogError("Enemy: Rigidbody2D, Health, Animator or Sprite Renderer is missing.", this);
            enabled = false;
        }
    }

    // Range checks on the values from the Inspector.
    private void ValidateValues()
    {
        if (moveSpeed < 0f)
        {
            Debug.LogWarning("Enemy: Move Speed can't be negative. Using 0 instead.", this);
            moveSpeed = 0f;
        }

        if (attackDamage < 0)
        {
            Debug.LogWarning("Enemy: Attack Damage can't be negative. Using 0 instead.", this);
            attackDamage = 0;
        }

        if (timeBetweenAttacks < 0f)
        {
            Debug.LogWarning("Enemy: Time Between Attacks can't be negative. Using 0 instead.", this);
            timeBetweenAttacks = 0f;
        }

        if (timeOnGroundBeforeBlink < 0f || blinkDuration < 0f)
        {
            Debug.LogWarning("Enemy: blink times can't be negative. Using 0 instead.", this);
            timeOnGroundBeforeBlink = Mathf.Max(timeOnGroundBeforeBlink, 0f);
            blinkDuration = Mathf.Max(blinkDuration, 0f);
        }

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

    // Decides what the enemy does this frame: nothing (dead / game over), wait (hurt), attack (in range) or chase.
    private void Update()
    {
        moveDirection = Vector2.zero;

        if (health.IsDead())
            return;

        if (GameManager.IsGameOver())
        {
            StopAttacking();
            PlayAnimation(AnimationNames.IdleState);
            return;
        }

        if (isHurt)
        {
            UpdateHurt();
            return;
        }

        if (isPlayerInRange)
        {
            FacePlayer();
            StartAttacking();
        }
        else
        {
            StopAttacking();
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

    // Called by EnemyPunchHitbox when the fist collider (turned on by the Punch animation) touches the player.
    public void HitPlayer(Player target)
    {
        if (target == null || !enabled || health.IsDead() || isHurt)
            return;

        target.TakeHit(attackDamage);
    }

    // Called by the player's PunchHitbox.
    public void TakeHit(int damage)
    {
        if (!enabled || health.IsDead())
            return;

        health.TakeDamage(damage);
        StopAttacking();   // getting hurt cancels the attack coroutine and resets its timer
        waitBeforeNextAttack = true;

        if (health.IsDead())
        {
            Die();
            return;
        }

        isHurt = true;
        PlayAnimation(AnimationNames.HurtState, true);
    }

    // Moves toward the player on the X axis. While not attacking / hurt / dying the enemy plays Idle.
    private void ChasePlayer()
    {
        float directionX = playerTransform.position.x - transform.position.x;
        moveDirection = new Vector2(Mathf.Sign(directionX), 0f);

        FacePlayer();
        PlayAnimation(AnimationNames.IdleState);
    }

    // Turns the enemy (and its fist hitbox) toward the player.
    private void FacePlayer()
    {
        float direction = Mathf.Sign(playerTransform.position.x - transform.position.x);
        transform.localScale = new Vector3(direction * originalScaleX, transform.localScale.y, transform.localScale.z);
    }

    // The enemy stays hurt until the Hurt animation ends.
    private void UpdateHurt()
    {
        if (IsAnimationDone(AnimationNames.HurtState))
            isHurt = false;
    }

    // Starts the attack coroutine once (it keeps running while the player is in range).
    private void StartAttacking()
    {
        if (attackCoroutine == null)
            attackCoroutine = StartCoroutine(AttackLoop());
    }

    // Cancels the attack coroutine (player left the range, enemy got hurt, or game over).
    private void StopAttacking()
    {
        if (attackCoroutine == null)
            return;

        StopCoroutine(attackCoroutine);
        attackCoroutine = null;
    }

    // Punches, waits 2 seconds, and repeats while the player stays in range.
    // After getting hurt (the timer was reset), or if the last wait was cut short, the 2-second wait comes first.
    // The damage itself is dealt by the fist collider inside the Punch animation (EnemyPunchHitbox).
    private IEnumerator AttackLoop()
    {
        if (waitBeforeNextAttack)
        {
            PlayAnimation(AnimationNames.IdleState);
            yield return new WaitForSeconds(timeBetweenAttacks);
            waitBeforeNextAttack = false;
        }

        while (true)
        {
            PlayAnimation(AnimationNames.PunchState, true);
            yield return null;   // wait one frame so the animator enters the Punch state

            while (!UtilityFunctions.IsAnimationFinished(animator, AnimationNames.PunchState))
                yield return null;

            // if the player steps out and back in during the wait, the next attack still waits the full time
            waitBeforeNextAttack = true;
            PlayAnimation(AnimationNames.IdleState);
            yield return new WaitForSeconds(timeBetweenAttacks);
            waitBeforeNextAttack = false;
        }
    }

    // Plays the Die animation (falls and stays on the ground) and tells the GameManager the player won.
    private void Die()
    {
        isHurt = false;
        moveDirection = Vector2.zero;
        PlayAnimation(AnimationNames.DieState, true);

        if (GameManager.Instance != null)
            GameManager.Instance.PlayerWon();

        if (blinkAfterDeath)
            StartCoroutine(BlinkAndDisappear());
    }

    // Bonus: after the die animation, stay on the ground for a moment, blink for 1 second and disappear.
    private IEnumerator BlinkAndDisappear()
    {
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

    // Jumps to an animator state with Animator.Play (as shown in class).
    // Without restart, a state that is already playing is not started again.
    private void PlayAnimation(string stateName, bool restart = false)
    {
        if (!restart && animator.GetCurrentAnimatorStateInfo(0).IsName(stateName))
            return;

        animator.Play(stateName, 0, 0f);
    }

    // Like IsAnimationFinished, but only true once the animator is really in that state.
    private bool IsAnimationDone(string stateName)
    {
        return animator.GetCurrentAnimatorStateInfo(0).IsName(stateName) &&
               UtilityFunctions.IsAnimationFinished(animator, stateName);
    }
}
