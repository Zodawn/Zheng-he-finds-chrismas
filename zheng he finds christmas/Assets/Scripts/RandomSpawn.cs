using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class RandomSpawn : MonoBehaviour
{
    [SerializeField] private GameObject prefab;
    [SerializeField] private Vector2 localXBounds = new Vector2(-10f, 10f);

    private const int MaxInstances = 5;
    private readonly List<GameObject> spawnedObjects = new List<GameObject>();

    private void Start()
    {
        if (prefab == null)
        {
            Debug.LogError("RandomSpawn requires a prefab to be assigned.", this);
            enabled = false;
        }
    }

    private void Update()
    {
        spawnedObjects.RemoveAll(item => item == null);
        Keyboard keyboard = Keyboard.current;
        if (keyboard != null && keyboard.spaceKey.wasPressedThisFrame &&
            spawnedObjects.Count < MaxInstances)
        {
            SpawnPrefab();
        }
    }

    private void SpawnPrefab()
    {
        float minX = Mathf.Min(localXBounds.x, localXBounds.y);
        float maxX = Mathf.Max(localXBounds.x, localXBounds.y);
        Vector3 position = transform.position + new Vector3(
            Random.Range(minX, maxX),
            0f,
            0f);

        spawnedObjects.Add(Instantiate(prefab, position, prefab.transform.rotation));
    }
}
