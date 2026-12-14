
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameOverManager : MonoBehaviour
{
    public GameObject gameOverPanel;
    public TextMeshProUGUI bestScoreText;

    [Header("Tap To Start")]
    public GameObject tapToStartText;

    public bool IsGameStarted { get; private set; }
    public bool IsGameOver { get; private set; }

    void Start()
    {
        IsGameStarted = false;
        IsGameOver = false;

        Time.timeScale = 0f;

        gameOverPanel.SetActive(false);

        if (tapToStartText != null)
        {
            tapToStartText.SetActive(true);
        }
    }

    public void StartGame()
    {
        if (IsGameStarted || IsGameOver)
            return;

        IsGameStarted = true;

        if (tapToStartText != null)
        {
            tapToStartText.SetActive(false);
        }

        Time.timeScale = 1f;
    }

    public void GameOver(int score)
    {
        if (IsGameOver || !IsGameStarted)
            return;

        IsGameOver = true;

        GameObject musicObject =
            GameObject.Find("GameMusic");

        if (musicObject != null)
        {
            AudioSource music =
                musicObject.GetComponent<AudioSource>();

            if (music != null)
            {
                music.Stop();
            }
        }

        int best = PlayerPrefs.GetInt("BestScore", 0);

        if (score > best)
        {
            best = score;
            PlayerPrefs.SetInt("BestScore", best);
            PlayerPrefs.Save();
        }

        bestScoreText.text = "Best: " + best;

        gameOverPanel.SetActive(true);

        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex
        );
    }

    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}
