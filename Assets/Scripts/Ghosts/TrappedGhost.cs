using UnityEngine;
using System.Collections.Generic;

public class TrappedGhost : MonoBehaviour, IInteractable
{
    private enum TrappedState
    {
        Trapped,
        AwaitingRescue,
        Freed,
        RewardGiven
    }

    [Header("Dialogue References")]
    [SerializeField] private SpeechBubble speechBubble;

    [Header("Quest References")]
    [SerializeField] private GameObject barrier;
    [SerializeField] private GameObject rewardItem;

    [Header("Dialogue Data")]
    [TextArea(2, 5)]
    [SerializeField] private string trappedDialogue =
        "I cannot escape!";

    [TextArea(2, 5)]
    [SerializeField] private string waitingDialogue =
        "Please help me!";

    [TextArea(2, 5)]
    [SerializeField] private string freedDialogue =
        "I'm free! Take this as a reward.";

    [TextArea(2, 5)]
    [SerializeField] private string completedDialogue =
        "Thank you for saving me!";

    [Header("Current State")]
    [SerializeField] private TrappedState currentState =
        TrappedState.Trapped;

    private HashSet<PlayerController> nearbyPlayers = new();

    private Animator anim;

    private void Start()
    {
        anim = GetComponentInChildren<Animator>();

        if (speechBubble != null)
        {
            speechBubble.SetTarget(transform);
            speechBubble.Hide();
        }

        if (barrier != null)
            barrier.SetActive(true);

        if (rewardItem != null)
            rewardItem.SetActive(false);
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
            case TrappedState.Trapped:

                ShowDialogue(trappedDialogue);

                currentState = TrappedState.AwaitingRescue;
                break;

            case TrappedState.AwaitingRescue:

                ShowDialogue(waitingDialogue);
                break;

            case TrappedState.Freed:

                ShowDialogue(freedDialogue);

                if (anim != null)
                    anim.SetBool("Released", true);

                GiveReward();
                break;

            case TrappedState.RewardGiven:

                ShowDialogue(completedDialogue);

                if (anim != null)
                    anim.SetBool("Released", true);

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

            if (nearbyPlayers.Count == 0)
            {
                HideDialogue();
            }
        }
    }

    public void FreeGhost()
    {
        // Prevent the rescue quest from repeating
        if (currentState == TrappedState.Freed ||
            currentState == TrappedState.RewardGiven)
            return;

        currentState = TrappedState.Freed;

        // Remove the barrier
        if (barrier != null)
            barrier.SetActive(false);

        HideDialogue();
    }

    private void GiveReward()
    {
        currentState = TrappedState.RewardGiven;

        // Reveal the reward
        if (rewardItem != null)
            rewardItem.SetActive(true);
    }
}