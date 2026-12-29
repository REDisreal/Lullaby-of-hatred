using UnityEngine;
using UnityEngine.Serialization;

public class Spawner : MonoBehaviour
{
    [Header("Enemy")]
    [FormerlySerializedAs("Prefab")]
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private Transform player;
    [SerializeField] private float spawnInterval = 2f;
    [SerializeField] private float spawnRadius = 12f;

    [Header("Difficulty Scaling")]
    [SerializeField] private float hpMultiplierPerMinute = 2f;
    [SerializeField] private float damageMultiplierPerMinute = 2f;

    [Header("Boss")]
    [SerializeField] private GameObject miniBossPrefab;
    [SerializeField] private GameObject bossPrefab;
    [Header("Boss Spawn Time")]
    [SerializeField] private float miniBossSpawnTime = 30f;
    [SerializeField] private float bossSpawnTime = 60f;


    private float spawnTimer;
    private float elapsedTime;

    private bool miniBossSpawned;
    private bool bossSpawned;

    private void Update()
    {
        if (player == null) return;

        elapsedTime += Time.deltaTime;

        spawnTimer += Time.deltaTime;

        if (spawnTimer >= spawnInterval)
        {
            spawnTimer = 0f;
            SpawnEnemy();
        }

        if (!miniBossSpawned && elapsedTime >= miniBossSpawnTime)
        {
            miniBossSpawned = true;
            SpawnBoss(miniBossPrefab);
        }

        if (!bossSpawned && elapsedTime >= bossSpawnTime)
        {
            bossSpawned = true;
            SpawnBoss(bossPrefab);
        }
    }

    private void SpawnEnemy()
    {
        if (enemyPrefab == null) return;

        Vector3 position = GetSpawnPosition();

        GameObject enemy = Instantiate(
            enemyPrefab,
            position,
            Quaternion.identity
        );

        int completedMinutes = Mathf.FloorToInt(elapsedTime / 60f);

        float hpMultiplier = Mathf.Pow(
            hpMultiplierPerMinute,
            completedMinutes
        );

        float damageMultiplier = Mathf.Pow(
            damageMultiplierPerMinute,
            completedMinutes
        );
        Debug.Log($"Thời gian: {elapsedTime:F1}s | " +
            $"Số phút: {completedMinutes} | " +
            $"Hệ số damage: {damageMultiplier} | " + $"Hệ số HP: {hpMultiplier}");

        EnemyHealth health = enemy.GetComponentInChildren<EnemyHealth>();

        if (health != null)
        {
            health.SetHealthMultiplier(hpMultiplier);
        }

        EnemyAttack attack = enemy.GetComponentInChildren<EnemyAttack>();

        if (attack != null)
        {
            attack.SetDamageMultiplier(damageMultiplier);
        }
    }

    private void SpawnBoss(GameObject prefab)
    {
        if (prefab == null)
        {
            Debug.LogWarning("Chưa gán prefab Boss!");
            return;
        }

        Instantiate(
            prefab,
            GetSpawnPosition(),
            Quaternion.identity
        );
    }

    private Vector3 GetSpawnPosition()
    {
        float angle = Random.Range(0f, 2f * Mathf.PI);

        Vector3 offset = new Vector3(
            Mathf.Cos(angle),
            Mathf.Sin(angle),
            0f
        ) * spawnRadius;

        return player.position + offset;
    }
}