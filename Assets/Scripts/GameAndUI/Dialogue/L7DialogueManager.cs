
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class L7DialogueManager : MonoBehaviour
{
    [Header("Dialogue References")]
    [SerializeField] private DialogueSO currentDialogue;
    [SerializeField] private GameObject dialogueBox;
    [SerializeField] private TMP_Text dialogueText;
    [SerializeField] private GameObject nameBox;
    [SerializeField] private TMP_Text nameText;

    [Header("Speakers")]
    [SerializeField] private string[] speakers =
    {
        "Bibi",
        "Percy",
        "Bibi"
    };

    [Header("Camera Focus")]
    [SerializeField] private CatSwitcher catSwitcher;
    [SerializeField] private float focusDuration = 2.5f;

    private PlayerControls playerControls;

    private int dialogueIndex;
    private bool dialogueActive;

    private void Awake()
    {
        playerControls = new PlayerControls();

        playerControls.Movement.Interact.performed
            += OnContinueDialogue;
    }

    private void OnEnable()
    {
        playerControls.Enable();
    }

    private void OnDisable()
    {
        playerControls.Disable();
    }

    private void Start()
    {
        StartDialogue(currentDialogue);
    }

    public void StartDialogue(DialogueSO newDialogue)
    {
        if (newDialogue == null ||
            newDialogue.lines == null ||
            newDialogue.lines.Length == 0)
        {
            Debug.LogError("Level 7 dialogue is missing!");
            FinishDialogue();
            return;
        }

        currentDialogue = newDialogue;
        dialogueIndex = 0;
        dialogueActive = true;

        ShowDialogue();
    }

    private void ShowDialogue()
    {
        if (dialogueIndex >= currentDialogue.lines.Length)
        {
            FinishDialogue();
            return;
        }

        DialogueLine line =
            currentDialogue.lines[dialogueIndex];

        // Display dialogue box
        dialogueBox.SetActive(true);
        nameBox.SetActive(true);

        // Display dialogue text
        dialogueText.text = line.text;

        // Display the speaking cat's name
        if (speakers != null &&
            dialogueIndex < speakers.Length)
        {
            nameText.text = speakers[dialogueIndex];
        }
        else
        {
            nameText.text = "";
        }

        // Play dialogue sound
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayDialogueSound();
        }

        // Pan toward the portal if requested
        if (line.panCameraToPortal &&
            catSwitcher != null)
        {
            catSwitcher.PanToPortal();
        }

        // Pan toward the ghost if requested
        if (line.panCameraToGhost &&
            catSwitcher != null &&
            catSwitcher.GhostCameraFocus != null)
        {
            catSwitcher.PanToTarget(
                catSwitcher.GhostCameraFocus,
                focusDuration
            );
        }
    }

    private void OnContinueDialogue(
        InputAction.CallbackContext context)
    {
        if (!dialogueActive || Time.timeScale == 0f)
            return;

        dialogueIndex++;

        ShowDialogue();
    }

    private void FinishDialogue()
    {
        dialogueActive = false;

        if (dialogueBox != null)
            dialogueBox.SetActive(false);

        if (nameBox != null)
            nameBox.SetActive(false);
    }

    private void OnDestroy()
    {
        playerControls.Movement.Interact.performed
            -= OnContinueDialogue;

        playerControls.Dispose();
    }
}
