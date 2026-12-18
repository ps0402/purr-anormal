
using UnityEngine;

public class TutorialTrigger : MonoBehaviour
{
    [SerializeField] private TutorialManager tutorialManager;
    [SerializeField] private DialogueSO ghostTutorialDialogue;

    private bool hasTriggered;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        PlayerController player =
            collision.GetComponentInParent<PlayerController>();

        if (player != null && !hasTriggered)
        {
            hasTriggered = true;

            tutorialManager.StartDialogue(ghostTutorialDialogue);
        }
    }
}
