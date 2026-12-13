using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [System.Serializable]        // permet à Unity d'afficher cette classe dans l'Inspector
    public class EnemyEntry
    {
        public GameObject prefab;
        public float weight;     // plus c'est grand, plus il apparaît souvent
    }

    [SerializeField] private List<EnemyEntry> enemies;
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

        Instantiate(PickPrefab(), spawnPos, Quaternion.identity);
    }

    private GameObject PickPrefab()
    {
        float total = 0f;
        foreach (var enemy in enemies)
        {
            total += enemy.weight;
        }

        float random = Random.Range(0f, total);          // problème 2

        foreach (var enemy in enemies)
        {
            if (random < enemy.weight)
            {
                return enemy.prefab;          // problème 3 : on sort immédiatement
            }
            random -= enemy.weight;   // plus besoin de else, grâce au return
        }

        return enemies[0].prefab;     // problème 1 : sécurité si aucun n'a été trouvé
    }
}