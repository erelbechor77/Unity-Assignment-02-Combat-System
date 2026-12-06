using UnityEngine;
using UnityEngine.InputSystem;

// Player: walks with A / D and punches with the left mouse button.
// The punch itself is detected by the fist PunchHitbox collider, which the Punch animation turns on.
public class Player : MonoBehaviour
{
    [SerializeField] private float speed = 3f;    // walking speed (units per second)
    [SerializeField] private Animator animator;   // on the "Visual" child (Idle / Walk / Punch)
    [SerializeField] private Collider2D punchHitboxCollider;   // the fist collider (Visual / PunchHitbox)
    [SerializeField] private DamageFlash damageFlash;          // short flash when hit

    private Rigidbody2D rb;
    private Health health;
    private Vector2 movement = Vector2.zero;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        health = GetComponent<Health>();

        ValidateReferences();
    }

    // Null checks on the references and a range check on the speed.
    private void ValidateReferences()
    {
        if (rb == null || health == null || animator == null || punchHitboxCollider == null)
        {
            Debug.LogError("Player: Rigidbody2D, Health, Animator or Punch Hitbox Collider is missing.", this);
            enabled = false;
            return;
        }

        if (damageFlash == null)
            Debug.LogWarning("Player: Damage Flash is not assigned in the Inspector.", this);

        speed = UtilityFunctions.NotNegative(speed, "Speed", this);
    }

    // Input is read in Update, the movement itself is applied in FixedUpdate (physics).
    private void Update()
    {
        movement = Vector2.zero;

        UpdatePunchState();   // always runs, so the punch can finish even after the game ends
        if (GameManager.IsGameOver() || IsPunching())
        {
            SetWalking(false);
            return;
        }

        if (IsPunchPressed() && !animator.GetCurrentAnimatorStateInfo(AnimationNames.BaseLayer).IsName(AnimationNames.PunchState))
        {
            StartPunch();
            return;
        }

        ReadMovementInput();
        SetWalking(movement.sqrMagnitude > 0f);
        UpdateFacing();
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = Vector2.zero;

        if (movement != Vector2.zero)
            rb.MovePosition(rb.position + Time.fixedDeltaTime * speed * movement);
    }

    // Called by the enemy's PunchHitbox when its fist lands.
    public void TakeHit(int damage)
    {
        if (!enabled || health == null || health.IsDead() || GameManager.IsGameOver())
            return;

        health.TakeDamage(damage);

        if (damageFlash != null)
            damageFlash.Flash();

        if (health.IsDead())
            Die();
    }

    // The player has no death animation (not required) - it just stops and the game is lost.
    private void Die()
    {
        movement = Vector2.zero;
        rb.linearVelocity = Vector2.zero;
        SetWalking(false);
        animator.SetBool(AnimationNames.IsPunching, false);
        if (punchHitboxCollider != null)
            punchHitboxCollider.enabled = false;

        if (GameManager.Instance != null)
            GameManager.Instance.PlayerLost();

        enabled = false;   // no more input after the player dies
    }

    // A = left, D = right (new Input System, as in class).
    private void ReadMovementInput()
    {
        if (Keyboard.current == null)
            return;

        float moveX = 0f;
        if (Keyboard.current.dKey.isPressed)
            moveX += 1f;
        if (Keyboard.current.aKey.isPressed)
            moveX -= 1f;

        movement = new Vector2(moveX, 0f);
    }

    // Left mouse click.
    private bool IsPunchPressed()
    {
        return Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame;
    }

    // Starts the Punch animation; the animation turns the PunchHitbox collider on during the hit frames.
    private void StartPunch()
    {
        SetWalking(false);
        animator.SetBool(AnimationNames.IsPunching, true);
    }

    // Turns the IsPunching parameter off once the Punch animation finished (back to Idle / Walk).
    private void UpdatePunchState()
    {
        if (!IsPunching())
            return;

        AnimatorStateInfo state = animator.GetCurrentAnimatorStateInfo(AnimationNames.BaseLayer);
        bool punchFinished = state.IsName(AnimationNames.PunchState) &&
                             UtilityFunctions.IsAnimationFinished(animator, AnimationNames.PunchState);

        if (punchFinished)
            animator.SetBool(AnimationNames.IsPunching, false);
    }

    // True while a punch is playing.
    private bool IsPunching()
    {
        return animator.GetBool(AnimationNames.IsPunching);
    }

    // Switches between the Idle and Walk animations.
    private void SetWalking(bool isWalking)
    {
        animator.SetBool(AnimationNames.IsWalking, isWalking);
    }

    // Turns toward the walking direction (flipping also keeps the fist hitbox in front of the player).
    private void UpdateFacing()
    {
        UtilityFunctions.FaceDirection(transform, movement.x);
    }
}
