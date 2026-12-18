
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelExit : MonoBehaviour
{
    [Header("Ghost Tracking")]
    [SerializeField] private int ghostsInLevel = 0;

    public void FinishLevel()
    {
        int currentLevel = SceneManager.GetActiveScene().buildIndex;

        LevelProgressManager.CompleteLevel(currentLevel, ghostsInLevel);

        // Refresh the ghost counter
        if (PointsManager.Instance != null)
        {
            PointsManager.Instance.RefreshPoints();
        }
        
        // Return to the main menu
        SceneManager.LoadScene(0);
    }
}
