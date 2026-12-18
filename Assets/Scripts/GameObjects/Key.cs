
using UnityEngine;

public class Key : MonoBehaviour, IInteractable
{
    [SerializeField] private PortalTransport portalTransport;

    private bool isCollected = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        PlayerController player =
            collision.GetComponentInParent<PlayerController>();

        if (player != null && !isCollected)
        {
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
        }
    }

    public void Interact()
    {
        if (isCollected)
            return;

        if (portalTransport == null)
        {
            Debug.LogError("PortalTransport is not assigned!", this);
            return;
        }

        isCollected = true;

        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayCollectibleSound();
        }

        portalTransport.CollectKey();

        Destroy(gameObject);
    }
}
