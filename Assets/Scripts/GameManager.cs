using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public UIManager uiManager;
    public Transform floor;

    private int score = 0;
    private int highScore = 0;
    private const string HighScoreKey = "TowerBlocksHighScore";
    private Transform lastPlacedBlock;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
        }
        else
        {
            Instance = this;
        }
    }

    void Start()
    {
        // Initialize the tower and score
        lastPlacedBlock = floor;
        score = 0;

        // Load and display high score
        highScore = PlayerPrefs.GetInt(HighScoreKey, 0);
        uiManager.UpdateHighScoreText(highScore);
        uiManager.UpdateScoreText(score);
    }

    /// <summary>
    /// THIS IS ONE OF THE MISSING METHODS.
    /// Called by a block when it lands successfully.
    /// </summary>
    public void BlockLandedSuccessfully(Transform newBlock)
    {
        lastPlacedBlock = newBlock;
        AddScore();
    }

    /// <summary>
    /// THIS IS THE OTHER MISSING METHOD.
    /// Returns the Y position of the current highest block.
    /// </summary>
    public float GetTopBlockY()
    {
        return lastPlacedBlock.position.y;
    }

    void AddScore()
    {
        score++;
        uiManager.UpdateScoreText(score);

        if (score > highScore)
        {
            highScore = score;
            uiManager.UpdateHighScoreText(highScore);
            PlayerPrefs.SetInt(HighScoreKey, highScore);
        }
    }

    public void GameOver()
    {
        
        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}