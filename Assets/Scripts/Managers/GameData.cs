using System;
using UnityEngine;
using UnityEngine.SceneManagement;
public class GameData : MonoBehaviour
{
    public bool gameIsStarted = false;
    [SerializeField] CameraAnimationController cameraAnimationController;
    public EnemyHpPool enemyHpPool;
    public StatsCollector statsCollector;
    public WinLoseManager menuManager;

    public Action OnLVLEnded;
    public void StartGame()
    {
        gameIsStarted = true;
        cameraAnimationController.PlaceCameraInGamePoint();

    }
    public void StopGame()
    {
        gameIsStarted = false;
        OnLVLEnded?.Invoke();
    }

    public void RestartScene()
    {
        var active = SceneManager.GetActiveScene();
        SceneManager.LoadScene(active.buildIndex);
    }
}