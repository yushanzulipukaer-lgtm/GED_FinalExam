using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ScoreUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI scoreUI;
    [SerializeField] private ScoreManager scoreManager;

    private void OnEnable()
    {
        scoreManager.onScoreChange += UIUpdate;
    }
    private void OnDisable()
    {
        scoreManager.onScoreChange -= UIUpdate;
    }

    private void UIUpdate(int score)
    {
        scoreUI.text = "Current Score: " + score.ToString();
    }
}
