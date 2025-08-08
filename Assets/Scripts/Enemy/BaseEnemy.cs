using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using Zenject;

public class BaseEnemy : MonoBehaviour
{
    [SerializeField] protected GameObject target;

    [Header("Enemy Stats")]
    [SerializeField] float MaxHP;
    float currentHP;
    [SerializeField] protected float damage;

    [SerializeField] SkinnedMeshRenderer skinnedMeshRenderer;
    [SerializeField] Material damageMat;
    Material defaultMat;
    
    [Inject]
    public GameData gameData;
    
    protected virtual void Start()
    {
        defaultMat = skinnedMeshRenderer.material;
        currentHP = MaxHP;
    }
    public void Settarget(GameObject target)
    {
        this.target = target;
    }

    public void TakeDamage(float damage, GameObject target)
    {
        currentHP -= damage;
        Settarget(target);  
        TakeDamageAction();
        if (currentHP <= 0)
        {
            Die();
        }

        gameData.enemyHpPool.AddEnemyToPool(this, currentHP,MaxHP);
    }
    public virtual void TakeDamageAction()
    {
        // Миттєва зміна матеріалу на damageMat, потім повернення до defaultMat
        if (skinnedMeshRenderer != null && damageMat != null && defaultMat != null)
        {
            skinnedMeshRenderer.material = damageMat;
            DOVirtual.DelayedCall(0.1f, () => {
                if (skinnedMeshRenderer != null)
                    skinnedMeshRenderer.material = defaultMat;
            });
        }
        // Додаткові дії при отриманні шкоди, якщо потрібно
        // Наприклад, можна відобразити анімацію або звук
    }
    public void Die()
    {
        gameData.statsCollector.AddTotalKillStats();
        Destroy(gameObject);
    }

}
