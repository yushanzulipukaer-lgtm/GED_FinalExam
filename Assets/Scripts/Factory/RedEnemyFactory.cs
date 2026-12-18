using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RedEnemyFactory : SpawnFactory
{
    [SerializeField] private EnemyPool pool;
    [SerializeField] private Transform position;
    public override Enemy SpawnEnemy()
    {
        Enemy enemy = pool.GetEnemy(position);
        return enemy;
    }
}
