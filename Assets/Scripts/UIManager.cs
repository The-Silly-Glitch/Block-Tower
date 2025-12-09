using UnityEngine;
using TMPro; // Make sure to include this for TextMeshPro

public class UIManager : MonoBehaviour
{
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI highScoreText;

    public void UpdateScoreText(int newScore)
    {
        scoreText.text = "Score: " + newScore;
    }

    public void UpdateHighScoreText(int newHighScore)
    {
        highScoreText.text = "High Score: " + newHighScore;
    }
}