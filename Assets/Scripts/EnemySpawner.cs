using UnityEngine;
using System.Collections;

public class EnemySpawner : MonoBehaviour
{
    [Header("Enemy Settings")]
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private int maxEnemies = 5;
    [SerializeField] private float spawnDelay = 3f;
    [SerializeField] private float spawnRadius = 10f;

    [Header("Spawn Conditions")]
    [SerializeField] private bool spawnOnStart = true;
    [SerializeField] private bool infiniteSpawning = true;

    [Header("Sound Effects")]
    [SerializeField] private AudioClip spawnSound;
    [SerializeField] private AudioSource audioSource;


    private int currentEnemyCount = 0;

    void Start()
    {
        if (spawnOnStart)
        {
            StartCoroutine(SpawnRoutine());
        }
    }


    IEnumerator SpawnRoutine()
    {
        while (infiniteSpawning)
        {
            if (currentEnemyCount < maxEnemies)
            {
                SpawnEnemy();
            }

            yield return new WaitForSeconds(spawnDelay);
        }
    }

    void SpawnEnemy()
    {
        Vector3 spawnPosition = GetRandomSpawnPosition();
        GameObject newEnemy = Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);

        if (spawnSound != null)
        {
            if (audioSource == null)
                audioSource = GetComponent<AudioSource>();
            if (audioSource == null)
                audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.PlayOneShot(spawnSound);
        }
        EnemyAI enemyAI = newEnemy.GetComponent<EnemyAI>();
        if (enemyAI != null)
        {
            enemyAI.OnEnemyDeath += EnemyDied;
        }

        currentEnemyCount++;
    }

    Vector3 GetRandomSpawnPosition()
    {
        Vector2 randomCircle = Random.insideUnitCircle * spawnRadius;
        Vector3 randomPos = new Vector3(randomCircle.x, 0f, randomCircle.y);

        Vector3 spawnPoint = transform.position + randomPos;

        RaycastHit hit;
        if (Physics.Raycast(spawnPoint + Vector3.up * 10f, Vector3.down, out hit, 20f))
        {
            spawnPoint.y = hit.point.y;
        }
        else
        {
            spawnPoint.y = 0;
        }

        return spawnPoint;
    }

    void EnemyDied()
    {
        currentEnemyCount--;
    }
}