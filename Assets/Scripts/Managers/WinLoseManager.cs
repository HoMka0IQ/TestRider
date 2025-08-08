using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using Zenject;

public class WinLoseManager : MonoBehaviour
{
    [SerializeField] GameObject winPanel;
    [SerializeField] TMP_Text totalKillsWinPanel;
    [SerializeField] GameObject losePanel;
    [SerializeField] TMP_Text totalKillsLosePanel;

    [Inject]
    GameData gameData;

    public void Lose()
    {
        losePanel.SetActive(true);
        totalKillsLosePanel.text = gameData.statsCollector.GetTotalKillsStats().ToString();
        gameData.StopGame();
    }
    public void Win()
    {
        winPanel.SetActive(true);
        totalKillsWinPanel.text = gameData.statsCollector.GetTotalKillsStats().ToString();
        gameData.StopGame();
    }

}
