
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

[DefaultExecutionOrder(-100)]
public class PersistentUI : MonoBehaviour
{
    public static PersistentUI Instance;

    [Header("UI References")]
    [SerializeField] private GameObject healthUI;
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject gameOverScreen;
    [SerializeField] private GameObject interactTooltip;
    [SerializeField] private TMP_Text interactText;

    [Header("Scenes Without Gameplay UI")]
    [SerializeField]
    private string[] hiddenScenes =
    {
        "Main Menu",
        "Opening Cutscene",
        "Ending Cutscene"
    };

    public bool IsGameplayScene { get; private set; }

    [RuntimeInitializeOnLoadMethod(
        RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Initialize()
    {
        if (Instance != null)
            return;

        GameObject prefab =
            Resources.Load<GameObject>("PersistentUI");

        if (prefab == null)
        {
            Debug.LogError(
                "PersistentUI prefab not found in Resources!");
            return;
        }

        Instantiate(prefab);
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            gameObject.SetActive(false);
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);

        Debug.Log("Persistent UI initialized");
    }

    private void OnEnable()
    {
        if (Instance == this)
        {
            SceneManager.sceneLoaded += OnSceneLoaded;
        }
    }

    private void Start()
    {
        if (Instance == this)
        {
            UpdateUI(SceneManager.GetActiveScene());
        }
    }

    private void OnSceneLoaded(
        Scene scene, LoadSceneMode mode)
    {
        UpdateUI(scene);
    }
    public void ShowInteractionTooltip(bool show)
    {
        if (interactTooltip == null)
            return;

        bool menuOpen =
            (pausePanel != null && pausePanel.activeSelf) ||
            (gameOverScreen != null && gameOverScreen.activeSelf);

        bool shouldShow =
            show && IsGameplayScene && !menuOpen;

        if (interactTooltip.activeSelf != shouldShow)
        {
            interactTooltip.SetActive(shouldShow);
        }
    }
    public void SetInteractionText(string message)
{
    if (interactText != null)
    {
        interactText.text = message;
    }
}

    private void UpdateUI(Scene scene)
    {
        IsGameplayScene =
            System.Array.IndexOf(hiddenScenes, scene.name) == -1;

        if (healthUI != null)
            healthUI.SetActive(IsGameplayScene);

        if (pausePanel != null)
            pausePanel.SetActive(false);

        if (gameOverScreen != null)
            gameOverScreen.SetActive(false);

        if (interactTooltip != null)
            interactTooltip.SetActive(false);

        if (IsGameplayScene &&
            PointsManager.Instance != null)
        {
            PointsManager.Instance.RefreshPoints();
        }

    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}
