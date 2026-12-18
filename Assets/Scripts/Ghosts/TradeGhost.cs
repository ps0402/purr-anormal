using UnityEngine;
using System.Collections.Generic;

public class TradeGhost : MonoBehaviour, IInteractable
{
    private enum TradeState
    {
        Waiting,
        AwaitingCandy,
        TradeComplete
    }

    [SerializeField] public Transform ghost;

    [Header("Dialogue References")]
    [SerializeField] private SpeechBubble speechBubble;

    [Header("Quest References")]
    [SerializeField] private PlacementSpot candyPlacement;
    [SerializeField] private GameObject candle;

    [Header("Dialogue Data")]
    [TextArea(2, 5)]
    [SerializeField] private string requestDialogue =
        "Bring me a candy apple, and I'll give you a candle!";

    [TextArea(2, 5)]
    [SerializeField] private string waitingDialogue =
        "Have you found my candy apple yet?";

    [TextArea(2, 5)]
    [SerializeField] private string tradeDialogue =
        "Delicious! Here's your candle!";

    [TextArea(2, 5)]
    [SerializeField] private string completedDialogue =
        "Perhaps that candle could help someone else...";

    [Header("Current State")]
    [SerializeField] private TradeState currentState =
        TradeState.Waiting;

    private HashSet<PlayerController> nearbyPlayers = new();

    private void Start()
    {
        if (speechBubble != null)
        {
            speechBubble.SetTarget(
                ghost != null ? ghost : transform
            );

            speechBubble.Hide();
        }

        if (candle != null)
            candle.SetActive(false);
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

        PlayerController activePlayer = null;

        foreach (PlayerController player in nearbyPlayers)
        {
            if (player != null && player.isActiveAndEnabled)
            {
                activePlayer = player;
                break;
            }
        }

        if (activePlayer == null)
            return;

        switch (currentState)
        {
            case TradeState.Waiting:

                ShowDialogue(requestDialogue);

                currentState = TradeState.AwaitingCandy;
                break;

            case TradeState.AwaitingCandy:

                if (candyPlacement != null &&
                    candyPlacement.TryAcceptObject(activePlayer))
                {
                    if (candle != null)
                        candle.SetActive(true);

                    ShowDialogue(tradeDialogue);

                    currentState = TradeState.TradeComplete;
                }
                else
                {
                    ShowDialogue(waitingDialogue);
                }

                break;

            case TradeState.TradeComplete:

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

            // Flip ghost toward the nearby player
            if (ghost != null)
            {
                Vector2 direction =
                    (player.transform.position -
                    ghost.position).normalized;

                if ((direction.x < 0 &&
                     ghost.localScale.x > 0) ||
                    (direction.x > 0 &&
                     ghost.localScale.x < 0))
                {
                    ghost.localScale = new Vector3(
                        ghost.localScale.x * -1,
                        ghost.localScale.y,
                        ghost.localScale.z
                    );
                }
            }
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
}