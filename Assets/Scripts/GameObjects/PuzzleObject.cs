
using UnityEngine;

public class PuzzleObject : MonoBehaviour, IInteractable
{
    private enum ObjectState
    {
        Available,
        Carried,
        Placed,
        Consumed
    }

    [Header("Object Settings")]
    [SerializeField] private int objectID = 1;
    [SerializeField] private Vector3 carryOffset =
        new Vector3(0, 0.8f, 0);

    [Header("Current State")]
    [SerializeField] private ObjectState currentState =
        ObjectState.Available;

    private PlayerController nearbyPlayer;
    private PlayerController carrier;
    private Collider2D objectCollider;

    public int ObjectID => objectID;

    private void Awake()
    {
        objectCollider = GetComponent<Collider2D>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        PlayerController player =
            collision.GetComponentInParent<PlayerController>();

        if (player != null &&
            currentState == ObjectState.Available)
        {
            nearbyPlayer = player;
            player.SetNearbyInteractable(this);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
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
        if (currentState != ObjectState.Available ||
            nearbyPlayer == null ||
            !nearbyPlayer.isActiveAndEnabled)
            return;

        // Each cat can carry only one puzzle object.
        if (nearbyPlayer.GetComponentInChildren<PuzzleObject>() != null)
            return;

        carrier = nearbyPlayer;
        SoundManager.Instance.PlayCollectibleSound();
        carrier.ClearNearbyInteractable(this);

        currentState = ObjectState.Carried;
        objectCollider.enabled = false;

        transform.SetParent(carrier.transform, true);
        transform.position =
            carrier.transform.position + carryOffset;

        nearbyPlayer = null;
    }

    private void LateUpdate()
    {
        // Follow the carrier without affecting its physics.
        if (currentState == ObjectState.Carried &&
            carrier != null)
        {
            transform.position =
                carrier.transform.position + carryOffset;

            if (transform.parent != carrier.transform)
                transform.SetParent(carrier.transform, true);
        }
    }

    public bool Place(Transform placementPoint)
    {
        if (currentState != ObjectState.Carried ||
            placementPoint == null)
            return false;

        currentState = ObjectState.Placed;

        transform.SetParent(placementPoint, true);
        transform.position = placementPoint.position;

        carrier = null;
        objectCollider.enabled = false;

        return true;
    }

    public bool IsCarriedBy(PlayerController player)
    {
        return currentState == ObjectState.Carried &&
               carrier == player;
    }

    public bool Consume()
    {
        if (currentState != ObjectState.Carried)
            return false;

        currentState = ObjectState.Consumed;

        carrier = null;
        objectCollider.enabled = false;

        transform.SetParent(null);
        gameObject.SetActive(false);

        return true;
    }
}
