using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PlayingState : IState
{
    public void Enter()
    {
        Time.timeScale = 1f;
    }
    public void Tick()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
            GameManager.Instance.SpawnRedEnemy();
        if (Input.GetKeyDown(KeyCode.Alpha2))
            GameManager.Instance.SpawnYellowEnemy();
    }
    public void Exit()
    {
        Time.timeScale = 0f;
    }
}
