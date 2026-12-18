
using UnityEngine;
using TMPro;

public class PointsManager : MonoBehaviour
{
    public static PointsManager Instance;

    [SerializeField] private TMP_Text pointsText;
    [SerializeField] private int totalGhosts = 33;

    private int points;
    public int GhostsRemaining => points;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        RefreshPoints();
    }

    public void RefreshPoints()
    {
        int ghostsCleared =
            LevelProgressManager.GetTotalGhostsCleared();

        points = Mathf.Max(
            0, totalGhosts - ghostsCleared);

        UpdatePointsUI();
    }

    public void DecreasePoints(int amount)
    {
        points = Mathf.Max(0, points - amount);

        UpdatePointsUI();
    }

    public void ResetScore()
    {
        RefreshPoints();
    }

    private void UpdatePointsUI()
    {
        if (pointsText != null)
        {
            pointsText.text = "Ghosts: " + points;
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
