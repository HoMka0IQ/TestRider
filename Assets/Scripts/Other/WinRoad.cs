using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class WinRoad : MonoBehaviour
{
    [Inject]
     public GameData gameData;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            gameData.menuManager.Win();
        }
    }
}
