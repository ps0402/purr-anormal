
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    public static PauseMenu Instance;

    [Header("UI References")]
    [SerializeField] private GameObject pauseMenu;

    private GameObject tutorialText;
    private TutorialManager tutorialManager;

    private PlayerControls playerControls;

    private bool isPaused;
    private bool tutorialWasVisible;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }

        Instance = this;

        playerControls = new PlayerControls();

        playerControls.Movement.Pause.performed += OnPause;
    }

    private void OnEnable()
    {
        if (Instance != this)
            return;

        playerControls.Enable();

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        if (playerControls != null)
            playerControls.Disable();

        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnDestroy()
    {
        if (playerControls != null)
        {
            playerControls.Movement.Pause.performed -= OnPause;
            playerControls.Dispose();
        }

        if (Instance == this)
            Instance = null;
    }

    private void Start()
    {
        if (pauseMenu != null)
            pauseMenu.SetActive(false);
    }

    private void OnSceneLoaded(
        Scene scene, LoadSceneMode mode)
    {
        isPaused = false;
        tutorialWasVisible = false;

        Time.timeScale = 1f;

        if (pauseMenu != null)
            pauseMenu.SetActive(false);

        tutorialManager = null;
        tutorialText = null;
    }

    public void SetTutorialReferences(
        TutorialManager manager,
        GameObject text)
    {
        tutorialManager = manager;
        tutorialText = text;

        Debug.Log("Tutorial pause references assigned");
    }

    private bool CanPause()
    {
        if (PersistentUI.Instance == null)
            return false;

        if (!PersistentUI.Instance.IsGameplayScene)
            return false;

        if (GameOverManager.Instance != null &&
            GameOverManager.Instance.IsGameOver)
            return false;

        return true;
    }

    private void OnPause(
        InputAction.CallbackContext context)
    {
        if (!CanPause())
            return;

        if (isPaused)
            ResumeGame();
        else
            PauseGame();
    }

    public void PauseGame()
    {
        if (!CanPause() || isPaused || pauseMenu == null)
            return;

        isPaused = true;

        pauseMenu.SetActive(true);

        if (tutorialManager != null)
        {
            tutorialManager.RegisterAction(
                TutorialAction.Pause);
        }

        if (tutorialText != null)
        {
            tutorialWasVisible =
                tutorialText.activeSelf;

            tutorialText.SetActive(false);
        }

        Time.timeScale = 0f;
    }

    public void ResumeGame()
    {
        if (!isPaused)
            return;

        if (GameOverManager.Instance != null &&
            GameOverManager.Instance.IsGameOver)
            return;

        isPaused = false;

        if (pauseMenu != null)
            pauseMenu.SetActive(false);

        if (tutorialText != null)
        {
            tutorialText.SetActive(
                tutorialWasVisible);
        }

        Time.timeScale = 1f;
    }

    public void RestartLevel()
    {
        isPaused = false;

        Time.timeScale = 1f;

        if (GameOverManager.Instance != null)
        {
            GameOverManager.Instance.ResetLives();
        }

        if (PointsManager.Instance != null)
        {
            PointsManager.Instance.ResetScore();
        }

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().buildIndex);
    }

    public void ReturnToMainMenu()
    {
        isPaused = false;

        Time.timeScale = 1f;

        SceneManager.LoadScene("Main Menu");
    }
}
