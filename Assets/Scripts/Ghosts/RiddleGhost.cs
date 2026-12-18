using UnityEngine;
using System.Collections.Generic;

public class RiddleGhost : MonoBehaviour, IInteractable
{
    private enum RiddleState
    {
        Waiting,
        QuestActive,
        QuestComplete
    }

    [Header("Dialogue References")]
    [SerializeField] private SpeechBubble speechBubble;

    [Header("Quest References")]
    [SerializeField] private TrappedGhost trappedGhost;

    [Header("Dialogue Data")]
    [TextArea(2, 5)]
    [SerializeField] private string riddle =
        "Place them three to be free!";

    [TextArea(2, 5)]
    [SerializeField] private string completedDialogue =
        "Use your gift, pass through the rift!";

    [Header("Current State")]
    [SerializeField] private RiddleState currentState =
        RiddleState.Waiting;

    private HashSet<PlayerController> nearbyPlayers = new();

    private void Start()
    {
        if (speechBubble != null)
        {
            speechBubble.SetTarget(transform);
            speechBubble.Hide();
        }
    }

    public void Interact()
    {
        // Close the speech bubble if already open
        if (speechBubble != null &&
            speechBubble.gameObject.activeSelf)
        {
            HideDialogue();
            return;
        }

        switch (currentState)
        {
            case RiddleState.Waiting:

                ShowDialogue(riddle);

                currentState = RiddleState.QuestActive;
                break;

            case RiddleState.QuestActive:

                ShowDialogue(riddle);
                break;

            case RiddleState.QuestComplete:

                ShowDialogue(completedDialogue);
                break;
        }
    }

    private void ShowDialogue(string message)
    {
        if (speechBubble != null)
        {
            speechBubble.Show(message);
        }
    }

    public void HideDialogue()
    {
        if (speechBubble != null)
        {
            speechBubble.Hide();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        PlayerController player =
            collision.GetComponentInParent<PlayerController>();

        if (player != null)
        {
            nearbyPlayers.Add(player);
            player.SetNearbyInteractable(this);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        PlayerController player =
            collision.GetComponentInParent<PlayerController>();

        if (player != null)
        {
            nearbyPlayers.Remove(player);
            player.ClearNearbyInteractable(this);

            // Hide dialogue when neither cat is nearby
            if (nearbyPlayers.Count == 0)
            {
                HideDialogue();
            }
        }
    }

    public void CompleteQuest()
    {
        currentState = RiddleState.QuestComplete;

        // Update the dialogue if already visible
        if (speechBubble != null &&
            speechBubble.gameObject.activeSelf)
        {
            ShowDialogue(completedDialogue);
        }

        // Release the trapped ghost
        if (trappedGhost != null)
        {
            trappedGhost.FreeGhost();
        }
    }
}