using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class YellowEnemyFactory : SpawnFactory
{
    [SerializeField] Enemy redEnemyPrefab;
    [SerializeField] Transform position;
    public override Enemy SpawnEnemy()
    {
        Enemy enemy = Instantiate(redEnemyPrefab, position);
        return enemy;
    }
}
