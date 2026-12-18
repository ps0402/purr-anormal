using UnityEngine;
using UnityEngine.SceneManagement;

public class OpeningCutscene : MonoBehaviour
{
    public void EndCutscene()
    {
        SceneManager.LoadScene(1);
    }
}
