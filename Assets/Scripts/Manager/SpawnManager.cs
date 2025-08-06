using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class SpawnManager : MonoBehaviour
{
    [SerializeField] private List<Transform> spawnZones;
    [SerializeField] private List<GameObject> enemyPrefabs;
    private int minWaveEnemyCount = 5;
    private int maxWaveEnemyCount = 10;
    private float minTimBetweenWaves = 10f;
    private float maxTimeBetweenWaves = 20f;
    private bool isNextWaveReady = true;

    private void Start()
    {
        StartCoroutine(StartNextWave());
    }

    private void Update()
    {
        if (isNextWaveReady)
        {
            StartCoroutine(StartNextWave());
        }
    }

    private void SpawnEnemy()
    {
        int spawnIndex = Random.Range(0, spawnZones.Count);
        int enemyIndex = Random.Range(0, enemyPrefabs.Count);
        Instantiate(enemyPrefabs[enemyIndex], spawnZones[spawnIndex].position, spawnZones[spawnIndex].rotation);
    }

    private IEnumerator StartNextWave()
    {
        isNextWaveReady = false;
        int currentWaveEnemyCount = Random.Range(minWaveEnemyCount, maxWaveEnemyCount + 1);
        float timeBeforeNextWave = Random.Range(minTimBetweenWaves, maxTimeBetweenWaves);
        for (int i = 0; i < currentWaveEnemyCount; i++)
        {
            SpawnEnemy();
        }
        yield return new WaitForSeconds(timeBeforeNextWave);
        isNextWaveReady = true;
    }


}
