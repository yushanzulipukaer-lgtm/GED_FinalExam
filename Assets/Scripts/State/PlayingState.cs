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
    public void Exit()
    {
        Time.timeScale = 0f;
    }
}
