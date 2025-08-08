using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class EnemyHpPool : MonoBehaviour
{
    [Header("UI Settings")]
    [SerializeField] GameObject uiPrefab; // Префаб UI елемента для HP
    [SerializeField] Transform canvasTransform; // Canvas для UI елементів
    
    private List<BaseEnemy> enemiesInPool = new List<BaseEnemy>();
    private Dictionary<BaseEnemy, GameObject> enemyUIElements = new Dictionary<BaseEnemy, GameObject>();
    
    public void AddEnemyToPool(BaseEnemy enemy,float currentHP,float maxHP)
    {
        // Перевіряємо, чи ворог вже є в пулі
        if (enemiesInPool.Contains(enemy))
        {
            // Оновлюємо дані в UI
            UpdateEnemyUI(enemy, currentHP, maxHP);
            return;
        }
        
        // Додаємо ворога в ліст
        enemiesInPool.Add(enemy);
        
        // Створюємо UI елемент
        GameObject uiElement = Instantiate(uiPrefab, canvasTransform);
        enemyUIElements.Add(enemy, uiElement);
        
        // Прикріпляємо UI до ворога (можна використовувати World Space Canvas або Screen Space)
        // Якщо використовується Screen Space, то UI буде слідувати за ворогом на екрані
        StartCoroutine(UpdateUIPosition(enemy, uiElement));
        
        // Оновлюємо дані в UI
        UpdateEnemyUI(enemy, currentHP, maxHP);
    }
    
    private void UpdateEnemyUI(BaseEnemy enemy, float currentHP, float maxHP)
    {
        if (enemyUIElements.ContainsKey(enemy))
        {
            GameObject uiElement = enemyUIElements[enemy];
            uiElement.GetComponent<HPController>().SetData(currentHP / maxHP); // Припускаємо, що gameData містить maxHP
        }
    }
    
    private IEnumerator UpdateUIPosition(BaseEnemy enemy, GameObject uiElement)
    {
        while (enemy != null && uiElement != null)
        {
            // Оновлюємо позицію UI елемента, щоб він слідував за ворогом
            Vector3 screenPosition = Camera.main.WorldToScreenPoint(enemy.transform.position + Vector3.up * 2f);
            uiElement.transform.position = screenPosition;
            
            yield return null;
        }
        
        // Якщо ворог знищений, видаляємо UI елемент
        if (uiElement != null)
        {
            Destroy(uiElement);
            enemyUIElements.Remove(enemy);
            enemiesInPool.Remove(enemy);
        }
    }
    
    // Метод для видалення ворога з пулу (викликається при знищенні ворога)
    public void RemoveEnemyFromPool(BaseEnemy enemy)
    {
        if (enemyUIElements.ContainsKey(enemy))
        {
            Destroy(enemyUIElements[enemy]);
            enemyUIElements.Remove(enemy);
        }
        enemiesInPool.Remove(enemy);
    }
}
