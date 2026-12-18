using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RedEnemyFactory : SpawnFactory
{
    [SerializeField] Enemy redEnemyPrefab;
    [SerializeField] Transform position;
    public override Enemy SpawnEnemy()
    {
        Enemy enemy = Instantiate(redEnemyPrefab, position);
        return enemy;
    }
}
