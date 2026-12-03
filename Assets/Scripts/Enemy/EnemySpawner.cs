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

        if (enemyPrefabs == null || enemyPrefabs.Length == 0)
        {
            Debug.LogError("EnemySpawner: the Enemy Prefabs array is empty.", this);
            return;
        }

        GameObject prefab = enemyPrefabs[Random.Range(0, enemyPrefabs.Length)];
        if (prefab == null)
        {
            Debug.LogError("EnemySpawner: one of the Enemy Prefabs is empty.", this);
            return;
        }

        Instantiate(prefab, spawnPoint.position, Quaternion.identity);
        Debug.Log($"Spawned enemy type: {prefab.name}");
    }
}
