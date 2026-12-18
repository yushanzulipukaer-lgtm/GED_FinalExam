using DG.Tweening;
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
        scoreUI.transform.DOKill();
        scoreUI.transform.localScale = Vector3.one;
        scoreUI.transform.DOPunchScale(new Vector3(0.2f, 0.2f, 0f), 0.4f, 4, 0.5f);
    }
}
