using UnityEngine;

// Sits on the punch collider in front of the player's fist.
// The Punch animation turns this collider on only during the hit frames.
public class PunchHitbox : MonoBehaviour
{
    [SerializeField] private int damage = 50;   // the player's punch deals 50 damage

    private void Awake()
    {
        if (damage < 0)
        {
            Debug.LogWarning("PunchHitbox: Damage can't be negative. Using 0 instead.", this);
            damage = 0;
        }
    }

    // Fires when the fist collider touches something; only the enemy's body (tag Enemy) is hurt.
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag(Tags.Enemy))
            return;

        Enemy enemy = other.GetComponent<Enemy>();
        if (enemy == null)
        {
            Debug.LogWarning($"PunchHitbox: {other.name} is tagged Enemy but has no Enemy script.", this);
            return;
        }

        enemy.TakeHit(damage);
    }
}
