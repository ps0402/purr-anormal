
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TutorialManager : MonoBehaviour
{
    [Header("Dialogue References")]
    [SerializeField] private DialogueSO currentDialogue;
    [SerializeField] private TutorialUI tutorialUI;

    [Header("Incorrect Action Reminder")]
    [SerializeField] private SpeechBubble actionReminderBubble;

    [SerializeField] private int incorrectAttemptsBeforeReminder = 3;

    [Header("Reminder Text Settings")]
    [SerializeField] private string actionKeyColor = "#326B65";

    [Header("Camera References")]
    [SerializeField] private CatSwitcher catSwitcher;

    private int incorrectActionAttempts;
    private int dialogueIndex;
    private bool tutorialFinished;

    private void Start()
    {
        if (currentDialogue == null || tutorialUI == null)
        {
            Debug.LogError("Tutorial references are missing!");
            return;
        }

        if (actionReminderBubble != null)
        {
            actionReminderBubble.Hide();
        }

        ShowDialogue();
    }

    public void PanToGhost()
    {
        if (catSwitcher != null &&
            catSwitcher.GhostCameraFocus != null)
        {
            catSwitcher.PanToTarget(
                catSwitcher.GhostCameraFocus
            );
        }
        else
        {
            Debug.LogError(
                "CatSwitcher or Ghost Camera Focus is missing!"
            );
        }
    }

    private void ShowDialogue()
    {
        // Reset incorrect action counter
        incorrectActionAttempts = 0;

        // Hide the previous action reminder
        if (actionReminderBubble != null)
        {
            actionReminderBubble.Hide();
        }

        if (dialogueIndex >= currentDialogue.lines.Length)
        {
            FinishTutorial();
            return;
        }

        DialogueLine line =
            currentDialogue.lines[dialogueIndex];

        // Display the main dialogue
        tutorialUI.ShowDialogue(line);

        Debug.Log(
            "Dialogue displayed. Index: " + dialogueIndex
        );

        // Play dialogue sound
        if (SoundManager.Instance != null &&
            SoundManager.Instance.isActiveAndEnabled)
        {
            SoundManager.Instance.PlayDialogueSound();
        }

        // Pan to portal
        if (line.panCameraToPortal)
        {
            Debug.Log("Portal camera pan requested!");

            if (catSwitcher != null)
            {
                catSwitcher.PanToPortal();
            }
        }

        // Pan to ghost
        if (line.panCameraToGhost)
        {
            Debug.Log("Ghost camera pan requested!");

            PanToGhost();
        }
    }

    public void StartDialogue(DialogueSO newDialogue)
    {
        currentDialogue = newDialogue;
        dialogueIndex = 0;
        tutorialFinished = false;

        ShowDialogue();
    }

    private string GetActionKey(TutorialAction action)
    {
        switch (action)
        {
            case TutorialAction.Move:
                return "A or D";

            case TutorialAction.Jump:
                return "Space";

            case TutorialAction.Interact:
                return "W";

            case TutorialAction.Attack:
                return "Enter";

            case TutorialAction.SwitchCat:
                return "Tab";

            case TutorialAction.Pause:
                return "Esc or P";

            default:
                return "W";
        }
    }

    public void RegisterAction(TutorialAction action)
    {
        if (tutorialFinished)
            return;

        if (currentDialogue == null ||
            dialogueIndex >= currentDialogue.lines.Length)
        {
            return;
        }

        DialogueLine currentLine =
            currentDialogue.lines[dialogueIndex];

        // Correct action
        if (currentLine.requiredAction == action)
        {
            dialogueIndex++;

            ShowDialogue();
        }
        else
        {
            // Incorrect action
            incorrectActionAttempts++;

            if (incorrectActionAttempts >=
                incorrectAttemptsBeforeReminder)
            {
                ShowActionReminder(
                    currentLine.requiredAction
                );
            }
        }
    }

    private void ShowActionReminder(
        TutorialAction requiredAction)
    {
        if (actionReminderBubble == null)
            return;

        string requiredKey =
            GetActionKey(requiredAction);

        string message =
            $"Press <b><color={actionKeyColor}>" +
            $"{requiredKey}</color></b> to continue.";

        // Duration defaults to zero, so bubble remains visible
        actionReminderBubble.Show(message);
    }

    private void FinishTutorial()
    {
        tutorialFinished = true;

        tutorialUI.HideDialogue();

        if (actionReminderBubble != null)
        {
            actionReminderBubble.Hide();
        }
    }
}
