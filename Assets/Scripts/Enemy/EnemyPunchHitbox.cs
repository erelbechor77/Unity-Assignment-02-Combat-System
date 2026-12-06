using UnityEngine;

// Sits on the collider in front of the enemy's fist.
// The enemy's Punch animation turns this collider on only during the hit frames,
// so the player gets hurt only if the fist really reaches them.
public class EnemyPunchHitbox : MonoBehaviour
{
    [SerializeField] private Enemy enemy;

    private Collider2D hitboxCollider;
    private bool hasHit;

    private void Awake()
    {
        hitboxCollider = GetComponent<Collider2D>();
        if (enemy == null || hitboxCollider == null)
        {
            Debug.LogError("EnemyPunchHitbox: Enemy or Collider2D is missing.", this);
            enabled = false;
        }
    }

    private void LateUpdate()
    {
        if (!hitboxCollider.enabled)
            hasHit = false;
    }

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

        hasHit = true;
        enemy.HitPlayer(player);
    }
}
