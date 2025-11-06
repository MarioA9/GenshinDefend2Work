using System.Collections;
using UnityEngine;
using Fusion;

public class EnemySpawner : NetworkBehaviour
{
    [Header("Prefabs y Spawn Points")]
    public NetworkPrefabRef enemyPrefab; // Asigna el prefab NetworkObject del enemigo
    public Transform[] spawnPoints;

    [Header("Tiempos de invocación")]
    public float spawnInterval = 1.0f; // tiempo entre cada enemigo

    public void StartSpawning(int enemyCount)
    {
        if (!HasStateAuthority) return;
        StartCoroutine(SpawnEnemiesRoutine(enemyCount));
    }

    private IEnumerator SpawnEnemiesRoutine(int count)
    {
        for (int i = 0; i < count; i++)
        {
            // elegir punto aleatorio
            Transform spawn = spawnPoints[Random.Range(0, spawnPoints.Length)];
            Runner.Spawn(enemyPrefab, spawn.position, Quaternion.identity, inputAuthority: null);
            yield return new WaitForSeconds(spawnInterval);
        }
    }
}
