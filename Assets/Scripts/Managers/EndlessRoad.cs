using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class EndlessRoad : MonoBehaviour
{
    public GameObject[] roadPrefabs;
    public int segmentsOnScreen = 5;
    [SerializeField] float segmentLength = 52.5f;
    public Transform player;
    
    [Header("Special Segment Settings")]
    public GameObject specialSegmentPrefab; // Спеціальний сегмент
    public int segmentsBeforeSpecial = 10; // Кількість звичайних сегментів перед спеціальним
    public bool stopGenerationAfterSpecial = false; // Зупинити генерацію після спеціального сегменту

    private List<GameObject> activeSegments = new List<GameObject>();
    private float spawnZ = 0f;
    private int segmentsSpawned = 0; // Лічильник створених сегментів
    private bool specialSegmentSpawned = false; // Чи створений спеціальний сегмент
    private bool generationStopped = false; // Чи зупинена генерація

    [Inject]
    private DiContainer Container;
    void Start()
    {
        for (int i = 0; i < segmentsOnScreen; i++)
        {
            SpawnSegment(i == 0 ? 0 : Random.Range(0, roadPrefabs.Length));
        }
    }

    void Update()
    {
        if (generationStopped) return; // Якщо генерація зупинена, не робимо нічого
        
        if (player.position.z - 60f > spawnZ - segmentsOnScreen * segmentLength)
        {
            // Перевіряємо чи потрібно створити спеціальний сегмент
            if (!specialSegmentSpawned && segmentsSpawned >= segmentsBeforeSpecial)
            {
                SpawnSpecialSegment();
                if (stopGenerationAfterSpecial)
                {
                    generationStopped = true;
                }
            }
            else if (!specialSegmentSpawned || !stopGenerationAfterSpecial)
            {
                SpawnSegment(Random.Range(0, roadPrefabs.Length));
            }
            
            DeleteSegment();
        }
    }

    void SpawnSegment(int prefabIndex)
    {
        GameObject go = Instantiate(roadPrefabs[prefabIndex], Vector3.forward * spawnZ, Quaternion.identity);
        go.transform.rotation = Quaternion.Euler(-90, 0, 0);
        activeSegments.Add(go);
        spawnZ += segmentLength;
        segmentsSpawned++;
    }

    void SpawnSpecialSegment()
    {
        if (specialSegmentPrefab != null)
        {
            GameObject go = Container.InstantiatePrefab(specialSegmentPrefab, Vector3.forward * spawnZ, Quaternion.identity, null);
            go.transform.rotation = Quaternion.Euler(-90, 0, 0);
            activeSegments.Add(go);
            spawnZ += segmentLength;
            specialSegmentSpawned = true;
            Debug.Log("Special segment spawned!");
        }
        else
        {
            Debug.LogWarning("Special segment prefab is not assigned!");
        }
    }

    void DeleteSegment()
    {
        Destroy(activeSegments[0]);
        activeSegments.RemoveAt(0);
    }
}
