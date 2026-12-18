using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PausedState : IState
{
    public void Enter()
    {
        Time.timeScale = 0f;
    }
    public void Tick()
    {

    }
    public void Exit()
    {
        Time.timeScale = 1f;
    }
}
