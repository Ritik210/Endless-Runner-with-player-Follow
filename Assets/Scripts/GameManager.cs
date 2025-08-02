using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    private bool isGameOver = false;
    public GameObject gameOverUI;
    public Text gameoverScoreText;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void GameOver()
    {
        if (isGameOver) return;

        isGameOver = true;
        //Debug.Log("Game Over!");
        gameoverScoreText.text = ScoreManager.instance.scoreText.text;
        gameOverUI.SetActive(true);
        Invoke("RestartGame", 2f); // Restart after 2 seconds
    }

    private void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
