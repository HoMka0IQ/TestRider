using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StatsCollector : MonoBehaviour
{
    int totalKills;
    private void Start()
    {
        totalKills = PlayerPrefs.GetInt("TotalKills");
    }
    public void AddTotalKillStats()
    {
        totalKills++;
        PlayerPrefs.SetInt("TotalKills", totalKills);
    }
    public int GetTotalKillsStats()
    {
        return totalKills;
    }
}
