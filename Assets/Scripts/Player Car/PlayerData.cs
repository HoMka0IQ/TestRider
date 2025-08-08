using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
using Zenject;
using static UnityEngine.GraphicsBuffer;

public class PlayerData : MonoBehaviour
{
    [SerializeField] float maxPlayerHealth = 100f;
    float playerHealth = 100f;
    [SerializeField] Image healthBar;
    [SerializeField] GameObject healthBarUI;
    [SerializeField] Transform healthBarWorldPosition;

    public Vector3 screenPosition;
    [Inject]
    GameData gameData;
    private void Start()
    {
        playerHealth = maxPlayerHealth;
        healthBar.fillAmount = playerHealth / maxPlayerHealth;
    }
    void LateUpdate()
    {
        Vector3 screenPos = Camera.main.WorldToScreenPoint(healthBarWorldPosition.position);
        healthBarUI.transform.position = screenPos;
    }
    public void Damage(float damage)
    {
        playerHealth -= damage;
        healthBar.fillAmount = playerHealth / maxPlayerHealth;
        if (playerHealth <= 0)
        {
            playerHealth = 0;
            gameData.menuManager.Lose();
        }
    }

    public void KillPlayer()
    {
        Damage(10000);
    }
}

[CustomEditor(typeof(PlayerData))]
public class EndlessRoadEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        var endlessRoad = (PlayerData)target;

        GUILayout.Space(10);
        if (GUILayout.Button("Kill Player"))
        {
            endlessRoad.KillPlayer();
            EditorUtility.SetDirty(endlessRoad);
        }
    }
}