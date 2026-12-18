
using UnityEngine;
using UnityEngine.Events;

public class PlacementSpot : MonoBehaviour, IInteractable
{
    [Header("Puzzle References")]
    [SerializeField] private RescuePuzzle rescuePuzzle;
    [SerializeField] private Transform placementPoint;

    [Header("Placement Settings")]
    [SerializeField] private int requiredObjectID = 1;
    [SerializeField] private bool consumeObject;
    [SerializeField] private bool npcControlled;

    [Header("Visual Feedback")]
    [SerializeField] private SpriteRenderer spotSprite;
    [SerializeField] private Color completedColor = Color.green;

    [Header("Placement Events")]
    [SerializeField] private UnityEvent onObjectDelivered =
        new UnityEvent();

    [Header("Current State")]
    [SerializeField] private bool isFilled;

    private PlayerController nearbyPlayer;

    public bool IsFilled => isFilled;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (npcControlled)
            return;

        PlayerController player =
            collision.GetComponentInParent<PlayerController>();

        if (player != null && !isFilled)
        {
            nearbyPlayer = player;
            player.SetNearbyInteractable(this);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (npcControlled)
            return;

        PlayerController player =
            collision.GetComponentInParent<PlayerController>();

        if (player != null)
        {
            player.ClearNearbyInteractable(this);

            if (nearbyPlayer == player)
                nearbyPlayer = null;
        }
    }

    public void Interact()
    {
        if (npcControlled)
            return;

        if (TryAcceptObject(nearbyPlayer))
        {
            nearbyPlayer.ClearNearbyInteractable(this);
        }
    }

    public bool TryAcceptObject(PlayerController player)
    {
        if (isFilled || player == null ||
            !player.isActiveAndEnabled)
            return false;

        PuzzleObject carriedObject =
            player.GetComponentInChildren<PuzzleObject>();

        if (carriedObject == null ||
            !carriedObject.IsCarriedBy(player))
        {
            Debug.Log("Find an object first!");
            return false;
        }

        if (carriedObject.ObjectID != requiredObjectID)
        {
            Debug.Log("This object belongs somewhere else!");
            return false;
        }

        if (consumeObject)
        {
            if (!carriedObject.Consume())
                return false;
        }
        else
        {
            if (!carriedObject.Place(placementPoint))
                return false;
        }

        isFilled = true;

        if (spotSprite != null)
            spotSprite.color = completedColor;

        // Register Level 3 puzzle progress, if assigned.
        if (rescuePuzzle != null)
        {
            switch (requiredObjectID)
            {
                case 1:
                    rescuePuzzle.PlaceObject1();
                    break;

                case 2:
                    rescuePuzzle.PlaceObject2();
                    break;

                case 3:
                    rescuePuzzle.PlaceObject3();
                    break;
            }
        }

        onObjectDelivered.Invoke();

        return true;
    }
}
