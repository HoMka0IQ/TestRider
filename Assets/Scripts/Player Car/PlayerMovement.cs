using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using Zenject;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 10f;
    [SerializeField] private Animator carAnimator;
    [Inject]
    public GameData gameData;
    private void Start()
    {
        gameData.OnLVLEnded += StopCar;
    }
    void Update()
    {
        if (gameData.gameIsStarted == false)
        {
            return;
        }
        carAnimator.SetBool("StartAnim", true);
        // Автоматичний рух вперед по осі Z
        transform.position += transform.forward * moveSpeed * Time.deltaTime;
    }
    public void StopCar()
    {
        carAnimator.SetBool("StartAnim", false);
    }
}
