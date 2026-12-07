using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    [Header("Enemies")]
    [SerializeField] private EnemyPool enemyPool;

    public int enemyCount;

    [Min(1)]
    public int waveNumber = 1;

    [Header("Player")]
    [SerializeField] private Transform player;

    [Header("Powerup")]
    [SerializeField] private GameObject powerupPrefab;

    [Header("Spawn area")]
    [SerializeField, Min(0f)] private float spawnRange = 9f;

    private bool waveStarted;

    private void Start()
    {
        if (enemyPool == null)
        {
            Debug.LogError(
                "SpawnManager: назначь EnemyPool в инспекторе.",
                this
            );

            enabled = false;
            return;
        }

        if (player == null)
        {
            GameObject playerObject =
                GameObject.FindGameObjectWithTag("Player");

            if (playerObject != null)
            {
                player = playerObject.transform;
            }
        }

        if (player == null)
        {
            Debug.LogError(
                "SpawnManager: назначь Player в инспекторе.",
                this
            );

            enabled = false;
            return;
        }

        waveNumber = Mathf.Max(1, waveNumber);

        StartWave();
    }

    private void Update()
    {
        if (!waveStarted)
        {
            return;
        }

        enemyCount = enemyPool.ActiveCount;

        if (enemyCount == 0)
        {
            waveNumber++;
            StartWave();
        }
    }

    private void StartWave()
    {
        waveStarted = false;

        for (int i = 0; i < waveNumber; i++)
        {
            enemyPool.Spawn(GenerateSpawnPosition(), player);
        }

        enemyCount = enemyPool.ActiveCount;

        if (enemyCount == 0)
        {
            Debug.LogError(
                "SpawnManager: не удалось создать врагов. " +
                "Проверь префаб в EnemyPool.",
                this
            );

            enabled = false;
            return;
        }

        if (powerupPrefab != null)
        {
            Instantiate(
                powerupPrefab,
                GenerateSpawnPosition(),
                powerupPrefab.transform.rotation
            );
        }

        waveStarted = true;

        Debug.Log(
            $"Волна {waveNumber}: активных врагов — {enemyCount}.",
            this
        );
    }

    private Vector3 GenerateSpawnPosition()
    {
        return new Vector3(
            Random.Range(-spawnRange, spawnRange),
            0f,
            Random.Range(-spawnRange, spawnRange)
        );
    }
}