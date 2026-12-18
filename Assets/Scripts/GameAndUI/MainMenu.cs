
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MainMenu : MonoBehaviour
{
    [Header("Menu Panels")]
    [SerializeField] private GameObject saveSelectPanel;
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject levelSelectPanel;

    [Header("Ghost Progress")]
    [SerializeField] private TMP_Text ghostsRemainingText;
    [SerializeField] private int totalGhosts = 33;

    [Header("Completion Status")]
    [SerializeField] private TMP_Text tutorialStatus;
    [SerializeField] private TMP_Text level1Status;
    [SerializeField] private TMP_Text level2Status;
    [SerializeField] private TMP_Text level3Status;
    [SerializeField] private TMP_Text level4Status;
    [SerializeField] private TMP_Text level5Status;
    [SerializeField] private TMP_Text level6Status;
    [SerializeField] private TMP_Text level7Status;
    [SerializeField] private TMP_Text level8Status;
    [SerializeField] private TMP_Text level9Status;
    [SerializeField] private TMP_Text level10Status;

    public void PlayGame()
    {
        SceneManager.LoadScene("Opening Cutscene");
    }

    public void QuitGame()
    {
        Application.Quit();
        Debug.Log("Quit Game");
    }

    public void OpenLevelSelect()
    {
        saveSelectPanel.SetActive(false);
        mainMenuPanel.SetActive(false);
        levelSelectPanel.SetActive(true);

        UpdateLevelProgress();
    }

    public void CloseLevelSelect()
    {
        saveSelectPanel.SetActive(false);
        mainMenuPanel.SetActive(true);
        levelSelectPanel.SetActive(false);
    }

    public void LoadLevel(int levelIndex)
    {
        SceneManager.LoadScene(levelIndex);
    }

    // Select a save slot
    public void SelectSaveSlot(int slot)
    {
        LevelProgressManager.SelectSaveSlot(slot);

        saveSelectPanel.SetActive(false);
        mainMenuPanel.SetActive(true);
        levelSelectPanel.SetActive(false);

        // Refresh the persistent ghost counter
        if (PointsManager.Instance != null)
        {
            PointsManager.Instance.RefreshPoints();
        }

        UpdateLevelProgress();
    }

    // Update completion indicators
    private void UpdateLevelProgress()
    {
        tutorialStatus.text =
            LevelProgressManager.IsLevelCompleted(1)
            ? "Completed" : "Not Completed";

        level1Status.text =
            LevelProgressManager.IsLevelCompleted(2)
            ? "Completed" : "Not Completed";

        level2Status.text =
            LevelProgressManager.IsLevelCompleted(3)
            ? "Completed" : "Not Completed";

        level3Status.text =
            LevelProgressManager.IsLevelCompleted(4)
            ? "Completed" : "Not Completed";

        level4Status.text =
            LevelProgressManager.IsLevelCompleted(5)
            ? "Completed" : "Not Completed";

        level5Status.text =
            LevelProgressManager.IsLevelCompleted(6)
            ? "Completed" : "Not Completed";

        level6Status.text =
            LevelProgressManager.IsLevelCompleted(7)
            ? "Completed" : "Not Completed";

        level7Status.text =
            LevelProgressManager.IsLevelCompleted(8)
            ? "Completed" : "Not Completed";

        level8Status.text =
            LevelProgressManager.IsLevelCompleted(9)
            ? "Completed" : "Not Completed";

        level9Status.text =
            LevelProgressManager.IsLevelCompleted(10)
            ? "Completed" : "Not Completed";

        level10Status.text =
            LevelProgressManager.IsLevelCompleted(11)
            ? "Completed" : "Not Completed";

        int ghostsCleared =
            LevelProgressManager.GetTotalGhostsCleared();

        int ghostsRemaining =
            Mathf.Max(0, totalGhosts - ghostsCleared);

        if (ghostsRemainingText != null)
        {
            ghostsRemainingText.text =
                "Ghosts Remaining: " + ghostsRemaining
                + " / " + totalGhosts;
        }
    }
}
