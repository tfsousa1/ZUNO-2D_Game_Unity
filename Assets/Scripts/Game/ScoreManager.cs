
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ScoreManager : MonoBehaviour
{
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text keyCounterText;

    private int levelScore;

    private void Start()
    {
        UpdateScoreText();
        UpdateKeyCounterText();
    }

    public void AddScore(int amount)
    {
        levelScore += amount;
        UpdateScoreText();
    }

    public void AddKeyFragment()
    {
        string levelName = SceneManager.GetActiveScene().name;

        if (ZunoProgress.CollectKey(levelName))
        {
            UpdateScoreText();
            UpdateKeyCounterText();
        }
    }

    public void CommitLevelScore()
    {
        ZunoProgress.CommitCollectibleScore(levelScore);

        levelScore = 0;

        UpdateScoreText();
    }

    private void UpdateScoreText()
    {
        int totalScore = ZunoProgress.KeyScore
                       + ZunoProgress.CollectibleScore
                       + levelScore;

        scoreText.text = "SCORE " + totalScore.ToString("000");
    }

    private void UpdateKeyCounterText()
    {
        keyCounterText.text = "KEY " + ZunoProgress.KeyCount + "/4";
    }
}
