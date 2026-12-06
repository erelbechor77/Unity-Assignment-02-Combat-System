using UnityEngine;
using UnityEngine.InputSystem;

// Player: walks with A / D and punches with the left mouse button.
// The punch itself is detected by the PunchHitbox collider, which the Punch animation turns on.
public class Player : MonoBehaviour
{
    [SerializeField] private float speed = 3f;    // walking speed (units per second)
    [SerializeField] private Animator animator;   // on the "Visual" child (Idle / Walk / Punch)
    [SerializeField] private Collider2D punchHitboxCollider; // FIX
    
    private Rigidbody2D rb;
    private Health health;
    private Vector2 movement = Vector2.zero;
    private float originalScaleX;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        health = GetComponent<Health>();
        originalScaleX = Mathf.Abs(transform.localScale.x);

        ValidateReferences();
    }

    // Null checks on the references and a range check on the speed.
    private void ValidateReferences()
    {
        if (rb == null || health == null || animator == null || punchHitboxCollider == null) // FIX
        {
            Debug.LogError("Player: Rigidbody2D, Health, Animator or Punch Hitbox Collider is missing.", this);
            enabled = false;
            return;
        }

        if (speed < 0f)
        {
            Debug.LogWarning("Player: Speed can't be negative. Using 0 instead.", this);
            speed = 0f;
        }
    }

    // Input is read in Update, the movement itself is applied in FixedUpdate (physics).
    private void Update()
    {
        movement = Vector2.zero;

        bool isPunching = IsPunching();   // always checked, so the punch can finish even after the game ends
        if (GameManager.IsGameOver() || isPunching)
        {
            SetWalking(false);
            return;
        }

        if (IsPunchPressed() && !animator.GetCurrentAnimatorStateInfo(0).IsName(AnimationNames.PunchState)) // FIX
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
        rb.linearVelocity = Vector2.zero; // FIX
        
        if (movement != Vector2.zero) // FIX
            rb.MovePosition(rb.position + Time.fixedDeltaTime * speed * movement);    
    }

    // Called by the enemy when its attack lands.
    public void TakeHit(int damage)
    {
        if (!enabled || health == null || health.IsDead() || GameManager.IsGameOver()) // FIX
            return;

        health.TakeDamage(damage);

        if (health.IsDead())
            Die();
    }

    // The player has no death animation (not required) - it just stops and the game is lost.
    private void Die()
    {
        movement = Vector2.zero;
        rb.linearVelocity = Vector2.zero;
        SetWalking(false); // FIX
        animator.SetBool(AnimationNames.IsPunching, false); // FIX
        if (punchHitboxCollider != null) // FIX
            punchHitboxCollider.enabled = false; // FIX
        
        if (GameManager.Instance != null)
            GameManager.Instance.PlayerLost();

        enabled = false;   // no more input after the player dies
    }

    // A = left, D = right (new Input System, as in class).
    private void ReadMovementInput()
    {
        if (Keyboard.current == null)
            return;

        float moveX = 0f; // FIX
        if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) // FIX
            moveX += 1f; // FIX
        if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) // FIX
            moveX -= 1f; // FIX

        movement = new Vector2(moveX, 0f); // FIX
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

    // True while the punch animation is still playing.
    private bool IsPunching()
    {
        if (!animator.GetBool(AnimationNames.IsPunching))
            return false;

        AnimatorStateInfo state = animator.GetCurrentAnimatorStateInfo(0);
        bool punchFinished = state.IsName(AnimationNames.PunchState) &&
                             UtilityFunctions.IsAnimationFinished(animator, AnimationNames.PunchState);

        if (punchFinished)
            animator.SetBool(AnimationNames.IsPunching, false);

        return !punchFinished;
    }

    // Switches between the Idle and Walk animations.
    private void SetWalking(bool isWalking)
    {
        animator.SetBool(AnimationNames.IsWalking, isWalking);
    }

    // Flipping the scale also flips the punch hitbox, so it is always in front of the player.
    private void UpdateFacing()
    {
        if (movement.x < 0f)
            SetFacingDirection(-1f);
        else if (movement.x > 0f)
            SetFacingDirection(1f);
    }

    private void SetFacingDirection(float direction)
    {
        transform.localScale = new Vector3(direction * originalScaleX, transform.localScale.y, transform.localScale.z);
    }
}
