using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class YellowEnemyFactory : SpawnFactory
{
    [SerializeField] EnemyPool pool;
    [SerializeField] Transform position;
    public override Enemy SpawnEnemy()
    {
        Enemy enemy = pool.GetEnemy(position);
        return enemy;
    }
}
