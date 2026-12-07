using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public sealed class EnemyPool : MonoBehaviour
{
    [SerializeField] private Enemy enemyPrefab;
    [SerializeField, Min(0)] private int prewarmCount = 10;

    private readonly Queue<Enemy> availableEnemies = new();
    private readonly HashSet<Enemy> activeEnemies = new();

    public int ActiveCount => activeEnemies.Count;

    private void Awake()
    {
        if (enemyPrefab == null)
        {
            Debug.LogError("EnemyPool: не назначен префаб врага.", this);
            return;
        }

        for (int i = 0; i < prewarmCount; i++)
        {
            availableEnemies.Enqueue(CreateEnemy());
        }
    }

    private Enemy CreateEnemy()
    {
        Enemy enemy = Instantiate(enemyPrefab, transform);
        enemy.gameObject.SetActive(false);

        return enemy;
    }

    public Enemy Spawn(Vector3 position, Transform target)
    {
        if (enemyPrefab == null)
        {
            return null;
        }

        Enemy enemy = null;

    
        while (availableEnemies.Count > 0 && enemy == null)
        {
            enemy = availableEnemies.Dequeue();
        }

        if (enemy == null)
        {
            enemy = CreateEnemy();
        }

        activeEnemies.Add(enemy);

        enemy.Spawn(
            this,
            position,
            enemyPrefab.transform.rotation,
            target
        );

        return enemy;
    }

    internal void Release(Enemy enemy)
    {
        if (!activeEnemies.Remove(enemy))
        {
            return;
        }

        enemy.PrepareForPool();
        availableEnemies.Enqueue(enemy);
    }

    internal void Forget(Enemy enemy)
    {
        activeEnemies.Remove(enemy);
    }
}