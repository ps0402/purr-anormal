using UnityEngine;
using UnityEngine.SceneManagement;

public class EndingCutscene : MonoBehaviour
{
    public void EndCutscene()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Main Menu");
    }
}
