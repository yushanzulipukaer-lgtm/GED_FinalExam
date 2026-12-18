using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Enemy : MonoBehaviour
{
    public abstract int GetScore();
    public abstract void Attack();
    protected EnemyPool pool;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("Projectile"))
        {
            int score = GetScore();
            ScoreManager.Instance.AddScore(score);
            pool.ReturnPool(this);
        }
    }

    public void SetPool(EnemyPool enemyPool)
    {
        pool = enemyPool;
    }
}
