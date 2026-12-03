using UnityEngine;

// Sits on the collider in front of the enemy's fist.
// The enemy's Punch animation turns this collider on only during the hit frames,
// so the player gets hurt only if the fist really reaches them.
public class EnemyPunchHitbox : MonoBehaviour
{
    [SerializeField] private Enemy enemy;

    private void Awake()
    {
        if (enemy == null)
            Debug.LogError("EnemyPunchHitbox: Enemy is not assigned in the Inspector.", this);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (enemy == null || !other.CompareTag(Tags.Player))
            return;

        Player player = other.GetComponent<Player>();
        if (player == null)
        {
            Debug.LogWarning($"EnemyPunchHitbox: {other.name} is tagged Player but has no Player script.", this);
            return;
        }

        enemy.HitPlayer(player);
    }
}
