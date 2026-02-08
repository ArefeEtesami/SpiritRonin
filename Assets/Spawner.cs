using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject enemyPrefab;
    public GameObject goodSpiritPrefab;

    public float spawnInterval = 2f;

    float camHeight;
    float camWidth;

    void Start()
    {
        Camera cam = Camera.main;
        camHeight = cam.orthographicSize;
        camWidth = camHeight * cam.aspect;

        InvokeRepeating("SpawnObject", 1f, spawnInterval);
    }

    void SpawnObject()
    {
        GameObject prefabToSpawn =
            Random.value > 0.3f ? enemyPrefab : goodSpiritPrefab;

        Vector2 spawnPos = GetSpawnPosition();

        GameObject obj = Instantiate(prefabToSpawn, spawnPos, Quaternion.identity);

        Vector2 dir = (-spawnPos).normalized;

        SimpleMove move = obj.GetComponent<SimpleMove>();
        move.moveDirection = dir;
    }

    Vector2 GetSpawnPosition()
    {
        int side = Random.Range(0, 4);

        switch (side)
        {
            case 0: // Top
                return new Vector2(Random.Range(-camWidth, camWidth), camHeight + 1);
            case 1: // Bottom
                return new Vector2(Random.Range(-camWidth, camWidth), -camHeight - 1);
            case 2: // Left
                return new Vector2(-camWidth - 1, Random.Range(-camHeight, camHeight));
            default: // Right
                return new Vector2(camWidth + 1, Random.Range(-camHeight, camHeight));
        }
    }
}