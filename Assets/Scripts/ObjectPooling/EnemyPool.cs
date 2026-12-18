using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyPool : MonoBehaviour
{
    [SerializeField] private Enemy enemyPrefab;
    
    private Stack<Enemy> enemies = new Stack<Enemy>();
    public Enemy GetEnemy(Transform spawnPoint)
    {
        Enemy enemy;

        if (enemies.Count > 0)
            enemy = enemies.Pop();
        else
            enemy = Instantiate(enemyPrefab, transform);

        enemy.transform.position = spawnPoint.position;
        enemy.SetPool(this);
        enemy.gameObject.SetActive(true);
        return enemy;
    }
    public void ReturnPool(Enemy enemy)
    {
        enemy.gameObject.SetActive(false);
        enemies.Push(enemy);
    }
}
