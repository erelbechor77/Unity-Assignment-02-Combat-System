using UnityEngine;

// Sits on the punch collider in front of the player's fist.
// The Punch animation turns this collider on only during the hit frames.
public class PunchHitbox : MonoBehaviour
{
    [SerializeField] private int damage = 50;   // the player's punch deals 50 damage

    private Collider2D hitboxCollider; // FIX
    private bool hasHit; // FIX
    
    private void Awake()
    {
        hitboxCollider = GetComponent<Collider2D>(); // FIX
        if (hitboxCollider == null) // FIX
        { // FIX
            Debug.LogError("PunchHitbox: Collider2D is missing.", this); // FIX
            enabled = false; // FIX
            return; // FIX
        } // FIX
        
        if (damage < 0)
        {
            Debug.LogWarning("PunchHitbox: Damage can't be negative. Using 0 instead.", this);
            damage = 0;
        }
    }

    private void LateUpdate() // FIX
    { // FIX
        if (!hitboxCollider.enabled) // FIX
            hasHit = false; // FIX
    } // FIX
    
    // Fires when the fist collider touches something; only the enemy's body (tag Enemy) is hurt.
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasHit || GameManager.IsGameOver() || !other.CompareTag(Tags.Enemy)) // FIX
            return;

        Enemy enemy = other.GetComponent<Enemy>();
        if (enemy == null)
        {
            Debug.LogWarning($"PunchHitbox: {other.name} is tagged Enemy but has no Enemy script.", this);
            return;
        }

        hasHit = true;
        enemy.TakeHit(damage);
    }
}
