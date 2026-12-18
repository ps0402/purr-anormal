
using UnityEngine;
using System.Collections.Generic;

public class ButtonController : MonoBehaviour
{
    public enum MovementMode
    {
        LowerToGround,
        Raise,
        Lower
    }

    private Animator buttonAnimator;
    private bool isTouching;
    private bool hasPanned = false;

    [Header("Box / Barrier Movement")]
    [SerializeField] private Transform box;
    [SerializeField] private Transform secondBox;
    [SerializeField] private float lowerSpeed = 2f;

    [SerializeField] private MovementMode movementMode =
        MovementMode.LowerToGround;

    [SerializeField] private float movementDistance = 3f;

    [Header("Shared Platform Movement (Optional)")]
    [SerializeField] private SharedPlatformController sharedPlatform1;
    [SerializeField] private SharedPlatformController sharedPlatform2;

    [Header("Ground Detection")]
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float groundCheckDistance = 10f;
    [SerializeField] private BoxCollider2D boxCollider;

    private Vector3 boxStartingPosition;
    private Vector3 secondBoxStartingPosition;

    [Header("Camera Focus")]
    [SerializeField] private CatSwitcher catSwitcher;
    [SerializeField] private Transform boxCameraFocus;
    [SerializeField] private Transform secondCameraFocus;

[SerializeField] private float cameraFocusDuration = 2f;
[SerializeField] private float secondCameraFocusDuration = 2f;

    private HashSet<Collider2D> touchingColliders = new();

    private void Awake()
    {
        buttonAnimator = GetComponent<Animator>();

        if (box != null)
        {
            boxStartingPosition = box.position;
        }

        if (secondBox != null)
        {
            secondBoxStartingPosition = secondBox.position;
        }
    }

    private void Update()
    {
        touchingColliders.RemoveWhere(collider =>
            collider == null ||
            !collider.enabled ||
            !collider.gameObject.activeInHierarchy
        );

        UpdateButtonState();

        if (sharedPlatform1 != null ||
            sharedPlatform2 != null)
        {
            return;
        }

        MoveBoxes();
    }

    /*
     * NORMAL BOX / BARRIER MOVEMENT
     */

    private void MoveBoxes()
    {
        if (box == null)
            return;

        Vector3 targetPosition = boxStartingPosition;

        if (isTouching)
        {
            switch (movementMode)
            {
                case MovementMode.LowerToGround:

                    RaycastHit2D hit = Physics2D.Raycast(
                        box.position,
                        Vector2.down,
                        groundCheckDistance,
                        groundLayer
                    );

                    if (hit.collider != null &&
                        boxCollider != null)
                    {
                        float boxHeight =
                            boxCollider.bounds.extents.y;

                        targetPosition = new Vector3(
                            box.position.x,
                            hit.point.y + boxHeight,
                            box.position.z
                        );
                    }
                    else
                    {
                        targetPosition = box.position;
                    }

                    break;

                case MovementMode.Raise:

                    targetPosition = boxStartingPosition +
                        Vector3.up * movementDistance;

                    break;

                case MovementMode.Lower:

                    targetPosition = boxStartingPosition +
                        Vector3.down * movementDistance;

                    break;
            }
        }

        box.position = Vector3.MoveTowards(
            box.position,
            targetPosition,
            lowerSpeed * Time.deltaTime
        );

        // Optional second box
        if (secondBox != null)
        {
            Vector3 displacement =
                box.position - boxStartingPosition;

            secondBox.position =
                secondBoxStartingPosition + displacement;
        }
    }

    /*
     * PLAYER DETECTION
     */

    private void OnTriggerEnter2D(Collider2D collision)
    {
        PlayerController player =
            collision.GetComponentInParent<PlayerController>();

        if (player == null)
            return;

        touchingColliders.Add(collision);

        player.SetTouchingButton(true);

        UpdateButtonState();
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        PlayerController player =
            collision.GetComponentInParent<PlayerController>();

        if (!touchingColliders.Remove(collision))
            return;

        if (player != null)
        {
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

        UpdateButtonState();
    }

    /*
     * BUTTON STATE
     */

    
private void UpdateButtonState()
{
    bool wasTouching = isTouching;

    isTouching = touchingColliders.Count > 0;

    // Button animation
    if (buttonAnimator != null)
    {
        buttonAnimator.SetBool(
            "isTouching",
            isTouching
        );
    }

    // Optional shared platform controllers
    if (sharedPlatform1 != null)
    {
        sharedPlatform1.SetButtonState(
            this,
            isTouching
        );
    }

    if (sharedPlatform2 != null &&
        sharedPlatform2 != sharedPlatform1)
    {
        sharedPlatform2.SetButtonState(
            this,
            isTouching
        );
    }

    // Only play sound when button is first pressed
    if (isTouching && !wasTouching)
    {
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayButtonSound();
        }

        // Only pan camera once
        if (!hasPanned && catSwitcher != null)
        {
            Transform focusTarget = boxCameraFocus;

            // Determine the first camera target
            if (focusTarget == null)
            {
                if (sharedPlatform1 != null)
                {
                    focusTarget =
                        sharedPlatform1.transform;
                }
                else if (sharedPlatform2 != null)
                {
                    focusTarget =
                        sharedPlatform2.transform;
                }
                else
                {
                    focusTarget = box;
                }
            }

            // Pan to one or two targets
            if (focusTarget != null ||
                secondCameraFocus != null)
            {
                hasPanned = catSwitcher.PanToTargets(
                    focusTarget,
                    secondCameraFocus,
                    cameraFocusDuration,
                    secondCameraFocusDuration
                );
            }
        }
    }
}


    /*
     * CLEANUP
     */

    private void OnDisable()
    {
        // Release this button from shared controllers
        if (sharedPlatform1 != null)
        {
            sharedPlatform1.SetButtonState(this, false);
        }

        if (sharedPlatform2 != null &&
            sharedPlatform2 != sharedPlatform1)
        {
            sharedPlatform2.SetButtonState(this, false);
        }

        touchingColliders.Clear();

        isTouching = false;

        if (buttonAnimator != null)
        {
            buttonAnimator.SetBool("isTouching", false);
        }
    }

    public bool Touching()
    {
        return isTouching;
    }
}
