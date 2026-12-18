
using UnityEngine;

public class TutorialPauseSetup : MonoBehaviour
{
    [SerializeField] private TutorialManager tutorialManager;
    [SerializeField] private GameObject tutorialText;

    private void Start()
    {
        if (PauseMenu.Instance == null)
        {
            Debug.LogError(
                "TutorialPauseSetup: PauseMenu not found!");
            return;
        }

        if (tutorialManager == null ||
            tutorialText == null)
        {
            Debug.LogError(
                "TutorialPauseSetup: Missing references!");
            return;
        }

        PauseMenu.Instance.SetTutorialReferences(
            tutorialManager,
            tutorialText);

        Debug.Log("TutorialPauseSetup successful");
    }
}
