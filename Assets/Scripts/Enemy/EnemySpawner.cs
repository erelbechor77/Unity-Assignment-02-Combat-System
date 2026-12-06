using UnityEngine;

// Spawns one random enemy type (Normal / Strong prefab variant) at a point defined in the scene.
public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private Transform spawnPoint;          // empty GameObject placed in the scene
    [SerializeField] private GameObject[] enemyPrefabs;     // Enemy_Normal and Enemy_Strong (Prefab Variants)

    private void Start()
    {
        SpawnRandomEnemy();
    }

    // Checks the references, picks a random enemy type and creates it at the spawn point.
    private void SpawnRandomEnemy()
    {
        if (spawnPoint == null)
        {
            Debug.LogError("EnemySpawner: Spawn Point is not assigned in the Inspector.", this);
            return;
        }

        if (!HasValidPrefabs())
            return;

        GameObject prefab = enemyPrefabs[Random.Range(0, enemyPrefabs.Length)];
        GameObject enemy = Instantiate(prefab, spawnPoint.position, Quaternion.identity);
        enemy.name = prefab.name;   // "Enemy_Strong" instead of "Enemy_Strong(Clone)" in the health log
        Debug.Log($"Spawned enemy type: {prefab.name}");
    }

    // The array must not be empty, and every entry must be an enemy prefab (with the Enemy script).
    private bool HasValidPrefabs()
    {
        if (enemyPrefabs == null || enemyPrefabs.Length == 0)
        {
            Debug.LogError("EnemySpawner: the Enemy Prefabs array is empty.", this);
            return false;
        }

        foreach (GameObject prefab in enemyPrefabs)
        {
            if (prefab == null || prefab.GetComponent<Enemy>() == null)
            {
                Debug.LogError("EnemySpawner: every Enemy Prefab must be set and have the Enemy script.", this);
                return false;
            }
        }

        return true;
    }
}
