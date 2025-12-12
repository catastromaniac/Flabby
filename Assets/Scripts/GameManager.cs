using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    // UI References (drag these in Inspector)
    public TextMeshProUGUI scoreText;
    public GameObject gameOverPanel;
    public TextMeshProUGUI finalScoreText;
    
    private int score = 0;
    
    void Start()
    {
        UpdateScoreDisplay();
        HideGameOverScreen(); // Make sure it's hidden at start
    }
    
    public void AddScore(int points)
    {
        score += points;
        UpdateScoreDisplay();
    }
    
    void UpdateScoreDisplay()
    {
        if (scoreText != null)
        {
            scoreText.text = "Score: " + score;
        }
    }
    
    public void GameOver()
    {
        Debug.Log("Game Over! Final Score: " + score);
        
        // Stop pipes from spawning
        PipeSpawner spawner = FindObjectOfType<PipeSpawner>();
        if (spawner != null)
        {
            spawner.enabled = false;
        }
        
        // Show game over screen
        ShowGameOverScreen();
    }
    
    void ShowGameOverScreen()
    {
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true); // Show the panel
            
            // Update final score text
            if (finalScoreText != null)
            {
                finalScoreText.text = "Score: " + score;
            }
        }
    }
    
    void HideGameOverScreen()
    {
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false); // Hide the panel
        }
    }
    
    // This will be called by the restart button
    public void RestartGame()
    {
        // Reload the current scene
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex
        );
    }
}