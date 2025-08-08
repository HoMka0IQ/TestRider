using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class EnemySpawner : MonoBehaviour
{
    public Enemy[] enemy;

    public int enemiesOnScreen = 5;
    [SerializeField] float spawnDistance = 40f;
    [SerializeField] float spawnXMin = -5f;
    [SerializeField] float spawnXMax = 5f;
    [SerializeField] float spawnZMinOffset = 0f;
    [SerializeField] float spawnZMaxOffset = 10f;
    public Transform player; // гравець/машинка

    [Inject]
    public GameData gameData;
    
    [Inject]
    private DiContainer Container;

    private List<GameObject> activeEnemies = new List<GameObject>();
    private float nextSpawnZ = 60f;

    // Start is called before the first frame update
    void Start()
    {
        for (int i = 0; i < enemiesOnScreen; i++)
        {
            SpawnEnemiesBatch();
        }
        gameData.OnLVLEnded += DestroyAllEnemy;
    }

    // Update is called once per frame
    void Update()
    {
        if (player.position.z + 100f > nextSpawnZ - enemiesOnScreen * spawnDistance)
        {
            SpawnEnemiesBatch();
        }
    }
    public void DestroyAllEnemy()
    {
        foreach (GameObject enemy in activeEnemies)
        {
            if (enemy != null)
            {
                Destroy(enemy);
            }
        }
        activeEnemies.Clear();
    }
    // Спавнить випадкову кількість ворогів за один раз
    void SpawnEnemiesBatch()
    {
        if (gameData.gameIsStarted == false)
        {
            return;
        }
        int count = Random.Range(1, enemiesOnScreen + 1); // Від 1 до enemiesOnScreen
        for (int i = 0; i < count; i++)
        {
            int prefabIndex = GetRandomEnemyIndexByChance();
            float x = Random.Range(spawnXMin, spawnXMax);
            float z = nextSpawnZ + Random.Range(spawnZMinOffset, spawnZMaxOffset);
            Vector3 spawnPos = new Vector3(x, 0f, z);
            // Використовуємо Zenject для створення ворога з ін'єкцією
            GameObject go = Container.InstantiatePrefab(enemy[prefabIndex].prefab, spawnPos, Quaternion.identity, null);
            activeEnemies.Add(go);
        }
        nextSpawnZ += spawnDistance;
    }
    // Додаю функцію для вибору індексу ворога за шансом spawnChance
    private int GetRandomEnemyIndexByChance()
    {
        float totalChance = 0f;
        for (int i = 0; i < enemy.Length; i++)
        {
            totalChance += enemy[i].spawnChance;
        }
        float randomValue = Random.value * totalChance;
        float cumulative = 0f;
        for (int i = 0; i < enemy.Length; i++)
        {
            cumulative += enemy[i].spawnChance;
            if (randomValue <= cumulative)
                return i;
        }
        return enemy.Length - 1; // fallback
    }
}
