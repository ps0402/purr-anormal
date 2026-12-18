using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class PumpkinNPC : MonoBehaviour, IInteractable
{
    private enum PumpkinState
    {
        Unlit,
        AwaitingCandle,
        Lit,
        Rolling,
        Moved
    }

    [Header("Dialogue References")]
    [SerializeField] private SpeechBubble speechBubble;

    [Header("Quest References")]
    [SerializeField] private PlacementSpot candlePlacement;
    [SerializeField] private GameObject physicalBarrier;

    [Header("Pumpkin Appearance")]
    [SerializeField] private SpriteRenderer pumpkinSprite;
    [SerializeField] private Sprite unlitSprite;
    [SerializeField] private Sprite litSprite;

    [Header("Rolling Settings")]
    [SerializeField] private Transform rollDestination;
    [SerializeField] private float rollSpeed = 2f;
    [SerializeField] private float rotationSpeed = 180f;
    [SerializeField] private float dialogueDuration = 3f;

    [Header("Dialogue Data")]
    [TextArea(2, 5)]
    [SerializeField] private string requestDialogue =
        "It's so dark! I wish I had a candle...";

    [TextArea(2, 5)]
    [SerializeField] private string waitingDialogue =
        "Could you find me a candle?";

    [TextArea(2, 5)]
    [SerializeField] private string litDialogue =
        "Haha! I can see clearly now!";

    [TextArea(2, 5)]
    [SerializeField] private string completedDialogue =
        "Thanks for lighting the way!";

    [Header("Current State")]
    [SerializeField] private PumpkinState currentState =
        PumpkinState.Unlit;

    private HashSet<PlayerController> nearbyPlayers = new();

    private void Start()
    {
        if (speechBubble != null)
        {
            speechBubble.SetTarget(transform);
            speechBubble.Hide();
        }

        if (pumpkinSprite != null)
            pumpkinSprite.sprite = unlitSprite;

        if (physicalBarrier != null)
            physicalBarrier.SetActive(true);
    }

    public void Interact()
    {
        // Prevent interaction during transformation and rolling
        if (currentState == PumpkinState.Lit ||
            currentState == PumpkinState.Rolling)
            return;

        // Close dialogue if already open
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
            case PumpkinState.Unlit:
            case PumpkinState.AwaitingCandle:

                if (candlePlacement != null &&
                    candlePlacement.TryAcceptObject(activePlayer))
                {
                    StartCoroutine(LightAndRoll());
                    return;
                }

                if (currentState == PumpkinState.Unlit)
                {
                    ShowDialogue(requestDialogue);

                    currentState =
                        PumpkinState.AwaitingCandle;
                }
                else
                {
                    ShowDialogue(waitingDialogue);
                }

                break;

            case PumpkinState.Moved:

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

    private IEnumerator LightAndRoll()
    {
        currentState = PumpkinState.Lit;

        // Transform into a jack-o'-lantern
        if (pumpkinSprite != null)
            pumpkinSprite.sprite = litSprite;

        // Display transformation dialogue
        ShowDialogue(litDialogue);

        yield return new WaitForSeconds(dialogueDuration);

        HideDialogue();

        currentState = PumpkinState.Rolling;

        // Remove the physical barrier
        if (physicalBarrier != null)
            physicalBarrier.SetActive(false);

        // Prevent errors if the destination is missing
        if (rollDestination == null)
        {
            Debug.LogError(
                "PumpkinNPC: Roll Destination is not assigned!",
                this
            );

            currentState = PumpkinState.Moved;
            yield break;
        }

        // Determine rotation direction
        float direction =
            rollDestination.position.x > transform.position.x
                ? -1f
                : 1f;

        // Roll toward the destination
        while (rollDestination != null &&
            Vector3.Distance(
                transform.position,
                rollDestination.position) > 0.01f)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                rollDestination.position,
                rollSpeed * Time.deltaTime
            );

            // Rotate only the pumpkin sprite
            if (pumpkinSprite != null)
            {
                pumpkinSprite.transform.Rotate(
                    0f,
                    0f,
                    direction * rotationSpeed * Time.deltaTime
                );
            }

            yield return null;
        }

        // Ensure the pumpkin reaches its exact destination
        if (rollDestination != null)
            transform.position = rollDestination.position;

        // Return the sprite to its upright orientation
        if (pumpkinSprite != null)
        {
            pumpkinSprite.transform.localRotation =
                Quaternion.identity;
        }

        currentState = PumpkinState.Moved;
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

            // Hide dialogue unless the transformation is happening
            if (nearbyPlayers.Count == 0 &&
                currentState != PumpkinState.Lit)
            {
                HideDialogue();
            }
        }
    }
}