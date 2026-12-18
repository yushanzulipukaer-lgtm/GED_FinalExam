using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RedEnemy : Enemy
{
    [SerializeField] private int score = 10;
    public override int GetScore()
    {
        return score;
    }
    public override void Attack()
    {
        
    }
}
