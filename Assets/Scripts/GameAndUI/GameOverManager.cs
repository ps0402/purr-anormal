
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameOverManager : MonoBehaviour
{
    public static GameOverManager Instance;

    [SerializeField] private int startingLives = 9;
    [SerializeField] private TMP_Text livesText;
    [SerializeField] private GameObject gameOverScreen;
    [SerializeField] private Animator healthTextAnim;

    private int currentLives;

    public bool IsGameOver => currentLives <= 0;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }

        Instance = this;

        currentLives = startingLives;
    }

    private void Start()
    {
        if (gameOverScreen != null)
        {
            gameOverScreen.SetActive(false);
        }

        UpdateLivesUI();
    }

    public void ChangeLives(int amount)
    {
        if (currentLives <= 0)
            return;

        currentLives += amount;

        currentLives = Mathf.Clamp(
            currentLives, 0, startingLives);

        UpdateLivesUI();

        if (healthTextAnim != null && amount < 0)
        {
            healthTextAnim.Play(
                "HealthTextUpdate", 0, 0f);
        }

        if (currentLives <= 0)
        {
            GameOver();
        }
    }

    public void ReduceLives()
    {
        ChangeLives(-1);
    }

    private void UpdateLivesUI()
    {
        if (livesText != null)
        {
            livesText.text =
                $"Lives: {currentLives} / {startingLives}";
        }
    }

    private void GameOver()
    {
        if (gameOverScreen != null)
        {
            gameOverScreen.SetActive(true);
        }

        Time.timeScale = 0f;
    }

    public void RestartLevel()
    {
        if (gameOverScreen != null)
        {
            gameOverScreen.SetActive(false);
        }

        ResetLives();

        if (PointsManager.Instance != null)
        {
            PointsManager.Instance.ResetScore();
        }

        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex);
    }

    public void ReturnToMainMenu()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene("Main Menu");
    }

    public void ResetLives()
    {
        currentLives = startingLives;

        UpdateLivesUI();

        if (gameOverScreen != null)
        {
            gameOverScreen.SetActive(false);
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }
}
