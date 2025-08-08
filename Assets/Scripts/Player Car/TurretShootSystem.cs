using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using Zenject;

public class TurretShootSystem : MonoBehaviour
{
    [Header("Shooting Settings")]
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private int poolSize = 20;
    [SerializeField] private Transform poolParent;

    [Header("Shooting stats")]
    [SerializeField] private float fireRate = 0.2f; // КД між пострілами (секунди)

    private float fireTimer = 0f;
    private List<BaseBullet> bulletPool;

    [Inject]
    public GameData gameData;

    void Start()
    {
        bulletPool = new List<BaseBullet>();
        AddBulletsToPool(poolSize);
    }

    // Додає count пуль у пул
    void AddBulletsToPool(int count)
    {
        for (int i = 0; i < count; i++)
        {
            GameObject bullet = Instantiate(bulletPrefab);
            bullet.transform.SetParent(poolParent, false); // Додаємо до батьківського об'єкта
            bullet.SetActive(false);
            bulletPool.Add(bullet.GetComponent<BaseBullet>());
        }
    }

    void Update()
    {
        fireTimer += Time.deltaTime;
        if (fireTimer >= fireRate)
        {
            fireTimer = 0f;
            Fire();
        }
    }

    void Fire()
    {
        if (gameData.gameIsStarted == false)
        {
            return;
        }
        BaseBullet bulletToFire = null;
        // Шукаємо неактивну пулю
        for (int i = 0; i < bulletPool.Count; i++)
        {
            if (!bulletPool[i].gameObject.activeSelf)
            {
                bulletToFire = bulletPool[i];
                break;
            }
        }
        // Якщо всі активні — створюємо нову
        if (bulletToFire == null)
        {
            AddBulletsToPool(1);
            bulletToFire = bulletPool[bulletPool.Count - 1];
        }
        bulletToFire.SetData(transform.root.gameObject);
        bulletToFire.transform.position = firePoint.position;
        bulletToFire.transform.rotation = firePoint.rotation;
        bulletToFire.gameObject.SetActive(true);
    }
}
