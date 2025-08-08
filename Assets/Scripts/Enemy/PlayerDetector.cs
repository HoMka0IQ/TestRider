using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerDetector : MonoBehaviour
{
    [SerializeField] BaseEnemy enemy;

    [Header("Trigger variable")]
    [SerializeField] float triggerRange;
    [SerializeField] SphereCollider triggerCollider;
    private void Start()
    {
        if (enemy == null)
        {
            enemy = transform.root.GetComponent<BaseEnemy>();
        }
        triggerCollider.radius = triggerRange;
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            enemy.Settarget(other.gameObject);
        }
    }
}
