using UnityEngine;
using System.Collections;

public class Enemy_Spawner : MonoBehaviour
{
    public GameObject EnemyPrefab;
    [Header("Enemy spawn batch")] // max and min enemies
    public int minEnemiesPerBatch = 3;
    public int maxEnemiesPerBatch = 4;
    [Header("Enemy spawn interval")] // spawn time 
    public float minSpawnInterval = 3f;
    public float maxSpawnInterval = 5f;
    [Header("radius")] // spawn radius
    public float spawnRadius = 2f;
 
    

    // Update is called once per frame
    void Start()
    {
        StartCoroutine(SpawnEnemies()); // starts the enemy spawn loop
    }
    private IEnumerator SpawnEnemies()
    {
        while (true)
        {
            float interval = Random.Range(minSpawnInterval, maxSpawnInterval); //returns a random interval for enemy spawn time 
            yield return new WaitForSeconds(interval);

            int enemiesBatchSize = Random.Range(minEnemiesPerBatch, maxEnemiesPerBatch); //determines a range of enemies spawn 
            for(int i = 0; i < enemiesBatchSize; i++)
            {
                Vector2 spawnOffset = Random.insideUnitCircle * spawnRadius;
                Vector2 spawnPosition = (Vector2)gameObject.transform.position + spawnOffset; //spawns varied radius

                Instantiate(EnemyPrefab, spawnPosition, Quaternion.identity); // spawns the set prefab under previous random params
            }
        }
    }
}
