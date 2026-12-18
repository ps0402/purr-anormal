
using UnityEngine;

public class BoxController : MonoBehaviour, IInteractable
{
    [SerializeField] private Transform key;
[SerializeField] private ButtonController button;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent<PlayerController>(out var player))
        {
            player.SetNearbyInteractable(this);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.TryGetComponent<PlayerController>(out var player))
        {
            player.ClearNearbyInteractable(this);
        }
    }

    public void Interact()
    {
       if (button.Touching())
    {
        key.SetParent(null);

        Destroy(gameObject);
    }
    }
}
