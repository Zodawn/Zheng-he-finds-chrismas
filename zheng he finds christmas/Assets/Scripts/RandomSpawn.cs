using System.Collections.Generic;
using UnityEngine;

public class RandomSpawn : MonoBehaviour
{
    [SerializeField] private GameObject prefab;
    [SerializeField] private float spawnInterval = 1f;
    [SerializeField] private Vector2 spawnAreaSize = new Vector2(20f, 20f);

    private const int MaxInstances = 5;
    private readonly List<GameObject> spawnedObjects = new List<GameObject>();
    private float spawnTimer;

    void Start()
    {
        if (prefab == null)
        {
            Debug.LogError("RandomSpawn requires a prefab to be assigned.", this);
            enabled = false;
            return;
        }

        SpawnPrefab();
    }

    void Update()
    {
        spawnedObjects.RemoveAll(item => item == null);
        if (spawnedObjects.Count >= MaxInstances)
        {
            return;
        }

        spawnTimer += Time.deltaTime;
        if (spawnTimer >= Mathf.Max(0.01f, spawnInterval))
        {
            spawnTimer = 0f;
            SpawnPrefab();
        }
    }

    private void SpawnPrefab()
    {
        float halfWidth = Mathf.Abs(spawnAreaSize.x) * 0.5f;
        float halfDepth = Mathf.Abs(spawnAreaSize.y) * 0.5f;
        Vector3 position = transform.position + new Vector3(
            Random.Range(-halfWidth, halfWidth),
            0f,
            Random.Range(-halfDepth, halfDepth));

        spawnedObjects.Add(Instantiate(prefab, position, prefab.transform.rotation));
    }
}
