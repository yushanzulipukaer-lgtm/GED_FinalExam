using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScoreManager : Singleton<ScoreManager>
{
    public event Action<int> onScoreChange;

    private int currentScore = 0;
    public void AddScore(int score)
    {
        currentScore += score;
        NotifyScoreChange(currentScore);
    }
    private void NotifyScoreChange(int score)
    {
        onScoreChange?.Invoke(score);
    }
}
