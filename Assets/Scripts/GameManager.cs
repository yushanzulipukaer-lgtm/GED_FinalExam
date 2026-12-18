using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : Singleton<GameManager>
{
    [SerializeField] SpawnFactory redEnemyFactoy;
    [SerializeField] SpawnFactory yellowEnemyFactoy;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
            SpawnRedEnemy();
        if (Input.GetKeyDown(KeyCode.Alpha2))
            SpawnYellowEnemy();
    }
    public void SpawnRedEnemy()
    {
        Enemy enemyRed = redEnemyFactoy.SpawnEnemy();
    }
    public void SpawnYellowEnemy()
    {
        Enemy enemyyellow = yellowEnemyFactoy.SpawnEnemy();
    }
}
