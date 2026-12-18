
using UnityEngine;
using TMPro;

public class KeyCounterUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PortalTransport portalTransport;
    [SerializeField] private TMP_Text keyText;
    [SerializeField] private GameObject dialoguePanel;
    private bool dialogueStarted = false;
    private bool dialogueFinished = false;
    [SerializeField] private GameObject keyBox;

    [Header("Text Colors")]
    [SerializeField] private Color normalColor =
        new Color32(61, 41, 38, 255);

    [SerializeField] private Color completedColor =
        new Color32(83, 107, 72, 255);

    private int previousKeyCount = -1;

    private void Start()
    {
        keyText.enabled = false;
        RefreshKeys();
    }

    private void Update()
    {

        if (!dialogueFinished && dialoguePanel != null)
        {
            // Detect when the dialogue first opens
            if (dialoguePanel.activeInHierarchy)
            {
                dialogueStarted = true;
            }

            // Only show the counter after dialogue closes
            if (dialogueStarted && !dialoguePanel.activeInHierarchy)
            {
                dialogueFinished = true;
                keyBox.SetActive(true);
                keyText.enabled = true;
            }
        }

        if (portalTransport == null)
            return;

        // Only update the text when a key is collected
        if (portalTransport.CollectedKeys != previousKeyCount)
        {
            RefreshKeys();
        }
    }

    public void RefreshKeys()
    {
        if (portalTransport == null || keyText == null)
            return;

        int collected = portalTransport.CollectedKeys;
        int required = portalTransport.RequiredKeys;

        keyText.text = "Keys: " + collected + " / " + required;

        if (portalTransport.HasAllKeys)
        {
            keyText.color = completedColor;
        }
        else
        {
            keyText.color = normalColor;
        }

        previousKeyCount = collected;
    }
}
