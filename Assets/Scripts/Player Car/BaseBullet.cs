using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BaseBullet : MonoBehaviour
{
    [SerializeField] float speed = 10f;
    [SerializeField] float lifeTime = 2f;
    [SerializeField] float damage = 50f;
    private float timer = 0f;

    [SerializeField] TrailRenderer trailRenderer;
    GameObject player;
    void OnEnable()
    {
        timer = 0f;
    }

    void Update()
    {
        // Рух вперед по осі Z локального простору
        transform.Translate(Vector3.forward * speed * Time.deltaTime);
        timer += Time.deltaTime;
        if (timer >= lifeTime)
        {
            HideBullet();
        }
    }
    public void SetData(GameObject plaeyr)
    {
        this.player = plaeyr;
    }
    public void HideBullet()
    {
        trailRenderer.Clear();  
        gameObject.SetActive(false);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            other.GetComponent<BaseEnemy>().TakeDamage(damage, player.transform.root.gameObject);
            HideBullet();
        }
    }
}
