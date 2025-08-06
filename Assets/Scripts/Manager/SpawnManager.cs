using UnityEngine;
using System.Collections.Generic;

public enum EnemyTypes
{
    CapsuleEnemy,
    CubeEnemy,
    SphereEnemy
}

public class SpawnManager : MonoBehaviour
{
    [SerializeField] private List<Transform> spawnZones;
    [SerializeField] private GameObject enemyPrefab;

    private void Start()
    {
        SpawnEnemy();
    }

    private void SpawnEnemy()
    {
        int spawnIndex = Random.Range(0, spawnZones.Count);
        Instantiate(enemyPrefab, spawnZones[spawnIndex].position, spawnZones[spawnIndex].rotation);
    }
}
