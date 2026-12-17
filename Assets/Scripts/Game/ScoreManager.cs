
using TMPro;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text keyCounterText;

    private int score;
    private int keyCount;

    private void Start()
    {
        UpdateScoreText();
        UpdateKeyCounterText();
    }

    public void AddScore(int amount)
    {
        score += amount;
        UpdateScoreText();
    }

    public void AddKeyFragment()
    {
        // Register the key fragment and award 100 points
        keyCount++;
        score += 100;

        UpdateScoreText();
        UpdateKeyCounterText();
    }

    private void UpdateScoreText()
    {
        scoreText.text = "SCORE " + score.ToString("000");
    }

    private void UpdateKeyCounterText()
    {
        keyCounterText.text = "KEY " + keyCount + "/4";
    }
}
