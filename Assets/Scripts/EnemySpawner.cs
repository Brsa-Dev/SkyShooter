using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private float spawnInterval = 1.5f;   // secondes entre deux ennemis
    [SerializeField] private float padding = 0.5f;         // marge par rapport aux bords

    private float nextSpawnTime = 0f;
    private float minX;
    private float maxX;
    private float spawnY;

    void Start()
    {
        Camera cam = Camera.main;
        minX = cam.ViewportToWorldPoint(new Vector3(0f, 0f, 0f)).x + padding;
        maxX = cam.ViewportToWorldPoint(new Vector3(1f, 0f, 0f)).x - padding;   // (1)
        spawnY = cam.ViewportToWorldPoint(new Vector3(0f, 1f, 0f)).y + 1f;     // (2)
    }

    void Update()
    {
        if (Time.time >= nextSpawnTime)
        {
            SpawnEnemy();
            nextSpawnTime = Time.time + spawnInterval;
        }
    }

    private void SpawnEnemy()
    {
        float x = Random.Range(minX, maxX);
        Vector3 spawnPos = new Vector3(x, spawnY, 0f);
        Instantiate(enemyPrefab, spawnPos, Quaternion.identity);
    }
}