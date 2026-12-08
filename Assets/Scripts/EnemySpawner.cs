using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    public Transform player;

    public float spawnInterval = 3f;
    public float spawnDistance = 10f;

    private float timer;

    void Update()
    {
        if (player == null || enemyPrefab == null)
            return;

        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            SpawnEnemy();
            timer = 0f;
        }
    }

    void SpawnEnemy()
    {
        Debug.Log("Enemy spawned!");

        Vector2 randomDirection = Random.insideUnitCircle.normalized;

        Vector2 spawnPosition =
            (Vector2)player.position + randomDirection * spawnDistance;

        spawnPosition.x = Mathf.Clamp(spawnPosition.x, -20f, 20f);
        spawnPosition.y = Mathf.Clamp(spawnPosition.y, -30f, 30f);

        GameObject enemy = Instantiate(
            enemyPrefab,
            spawnPosition,
            Quaternion.identity
        );

        EnemyMovement movement =
            enemy.GetComponent<EnemyMovement>();

        if (movement != null)
        {
            movement.player = player;
        }
    }
}