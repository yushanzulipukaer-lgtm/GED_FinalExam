using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;

public class GameManager : Singleton<GameManager>
{
    [SerializeField] SpawnFactory redEnemyFactoy;
    [SerializeField] SpawnFactory yellowEnemyFactoy;
    private IState currentState;
    // Start is called before the first frame update
    void Start()
    {
        ChangeState(new PlayingState());
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
            SpawnRedEnemy();
        if (Input.GetKeyDown(KeyCode.Alpha2))
            SpawnYellowEnemy();
        if (Input.GetKeyDown(KeyCode.O))
            ChangeState(new PlayingState());
        if (Input.GetKeyDown(KeyCode.P))
            ChangeState(new PausedState());
    }
    public void SpawnRedEnemy()
    {
        Enemy enemyRed = redEnemyFactoy.SpawnEnemy();
    }
    public void SpawnYellowEnemy()
    {
        Enemy enemyyellow = yellowEnemyFactoy.SpawnEnemy();
    }
    public void ChangeState(IState newState)
    {
        currentState?.Exit();
        currentState = newState;
        currentState?.Enter();
    }
}
