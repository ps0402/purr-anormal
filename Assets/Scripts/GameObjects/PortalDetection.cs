
using UnityEngine;
using UnityEngine.SceneManagement;

public class PortalDetection : MonoBehaviour
{
    private Portal parentPortal;

    [SerializeField] private PortalTransport parentTransport;

    private void Awake()
    {
        parentPortal = GetComponentInParent<Portal>();

        if (parentTransport == null)
            Debug.LogError("PortalTransport is not assigned!");
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        PlayerController player =
            collision.GetComponentInParent<PlayerController>();

        if (player != null)
        {
            if (parentPortal != null)
                parentPortal.SetVisibility(true);

            if (parentTransport != null)
            {
                parentTransport.SetNearbyPlayer(player);
                player.SetNearbyInteractable(parentTransport);
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        PlayerController player =
            collision.GetComponentInParent<PlayerController>();

        if (player != null)
        {
            bool isTutorial =
                SceneManager.GetActiveScene().name == "Tutorial";

            if (parentPortal != null && !isTutorial)
                parentPortal.SetVisibility(false);

            if (parentTransport != null)
            {
                parentTransport.ClearNearbyPlayer(player);
                player.ClearNearbyInteractable(parentTransport);
            }
        }
    }
}
