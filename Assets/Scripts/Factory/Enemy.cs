using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Enemy : MonoBehaviour
{
    public abstract int GetScore();
    public abstract void Attack();

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("Player"))
        {
            int score = GetScore();
            ScoreManager.Instance.AddScore(score);
            Destroy(gameObject);
        }
    }
}
