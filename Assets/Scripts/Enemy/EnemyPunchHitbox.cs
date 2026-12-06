using UnityEngine;

// Sits on the collider in front of the enemy's fist.
// The enemy's Punch animation turns this collider on only during the hit frames,
// so the player gets hurt only if the fist really reaches them.
public class EnemyPunchHitbox : MonoBehaviour
{
    [SerializeField] private Enemy enemy;

    private Collider2D hitboxCollider; // FIX
    private bool hasHit; // FIX
    
    private void Awake()
    {
        hitboxCollider = GetComponent<Collider2D>(); // FIX
        if (enemy == null || hitboxCollider == null) // FIX
        { // FIX
            Debug.LogError("EnemyPunchHitbox: Enemy or Collider2D is missing.", this); // FIX
            enabled = false; // FIX
        } // FIX
    }

    private void LateUpdate() // FIX
    { // FIX
        if (!hitboxCollider.enabled) // FIX
            hasHit = false; // FIX
    } // FIX
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasHit || enemy == null || !other.CompareTag(Tags.Player))
            return;

        Player player = other.GetComponent<Player>();
        if (player == null)
        {
            Debug.LogWarning($"EnemyPunchHitbox: {other.name} is tagged Player but has no Player script.", this);
            return;
        }

        hasHit = true; // FIX
        enemy.HitPlayer(player);
    }
}
