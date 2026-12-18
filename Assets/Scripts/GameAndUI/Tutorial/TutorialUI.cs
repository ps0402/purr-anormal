
using UnityEngine;
using TMPro;

public class TutorialUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private TMP_Text catName;
    [SerializeField] private TMP_Text dialogueText;
    [SerializeField] private GameObject dialogueBox;

    public void ShowDialogue(DialogueLine line)
    {
        if (dialogueBox != null)
            dialogueBox.SetActive(true);

        if (dialogueText != null)
            dialogueText.text = line.text;

        Debug.Log("Showing dialogue: " + line.text);
    }

    public void HideDialogue()
    {
        if (dialogueText != null)
            dialogueText.text = "";

        if (dialogueBox != null)
            dialogueBox.SetActive(false);
    }
}
