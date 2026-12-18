
using UnityEngine;
using System.Collections.Generic;

public class ButtonBridge : MonoBehaviour
{
    [Header("Bridge Reference")]
    [SerializeField] private GameObject bridge;

    [Header("Current State")]
    [SerializeField] private bool isPressed;

    [Header("Camera Focus")]
    [SerializeField] private CatSwitcher catSwitcher;

    private Animator buttonAnimator;

    private HashSet<Collider2D> touchingColliders = new();

    private void Awake()
    {
        buttonAnimator = GetComponent<Animator>();
        UpdateButton();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        PlayerController player =
            collision.GetComponentInParent<PlayerController>();

        if (player == null)
            return;

        bool wasPressed = isPressed;

        touchingColliders.Add(collision);

        player.SetTouchingButton(true);

        UpdateButton();

        // Pan only when the button is first pressed
        if (!wasPressed && isPressed)
        {
            if (catSwitcher != null && bridge != null)
            {
                catSwitcher.PanToTarget(bridge.transform, 2f);
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        PlayerController player =
            collision.GetComponentInParent<PlayerController>();

        if (touchingColliders.Remove(collision))
        {
            if (player != null)
            {
                // Check whether another collider belonging
                // to this player is still touching the button
                bool stillTouching = false;

                foreach (Collider2D other in touchingColliders)
                {
                    if (other != null &&
                        other.GetComponentInParent<PlayerController>()
                        == player)
                    {
                        stillTouching = true;
                        break;
                    }
                }

                player.SetTouchingButton(stillTouching);
            }

            UpdateButton();
        }
    }

    private void UpdateButton()
    {
        bool wasPressed = isPressed;

        touchingColliders.RemoveWhere(collider => collider == null);

        isPressed = touchingColliders.Count > 0;

        if (bridge != null)
            bridge.SetActive(isPressed);

        if (buttonAnimator != null)
            buttonAnimator.SetBool("isTouching", isPressed);

        if (isPressed && !wasPressed &&
            SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayButtonSound();
        }
    }
}
