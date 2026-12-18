using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class YellowEnemy : Enemy
{
    [SerializeField] private int score = 20;
    public override int GetScore()
    {
        return score;
    }
    public override void Attack()
    {

    }
}
