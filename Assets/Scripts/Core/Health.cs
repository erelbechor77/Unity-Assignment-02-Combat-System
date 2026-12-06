using UnityEngine;

// Shared health script for the player and the enemy.
// Logs the new value on every change and never goes below 0.
public class Health : MonoBehaviour
{
    [SerializeField] private int maxHealth = 100;   // starting health (100 for both, set in the Inspector)

    private int currentHealth;

    private void Awake()
    {
        if (maxHealth <= 0)
        {
            Debug.LogWarning($"{name}: Max Health must be above 0. Using 1 instead.", this);
            maxHealth = 1;
        }

        currentHealth = maxHealth;
    }

    // Lowers the health by the given amount and logs the new value.
    public void TakeDamage(int amount)
    {
        if (amount < 0)
        {
            Debug.LogWarning($"{name}: damage can't be negative ({amount}).", this);
            return;
        }

        if (amount == 0 || IsDead()) // FIX
            return;

        // health never drops below 0
        currentHealth = Mathf.Max(currentHealth - amount, 0);
        Debug.Log($"{name} health: {currentHealth}");
    }

    // True when the health reached 0.
    public bool IsDead()
    {
        return currentHealth <= 0;
    }

    // Used by the health bar.
    public int GetCurrentHealth()
    {
        return currentHealth;
    }

    public int GetMaxHealth()
    {
        return maxHealth;
    }
}
