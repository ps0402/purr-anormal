using System.Collections.Generic;
using UnityEngine;

public class WispFollower : MonoBehaviour, IInteractable
{
    [Header("Movement")]
    [SerializeField] private float followSpeed = 3f;
    [SerializeField] private float followDistance = 1.2f;
    [SerializeField] private float verticalOffset = 0.5f;
    [Header("Ground Collision")]
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private CircleCollider2D physicalCollider;
    [SerializeField] private float collisionPadding = 0.02f;

    [Header("Camera Focus")]
[SerializeField] private CatSwitcher catSwitcher;
[SerializeField] private Transform firstLanternFocus;
[SerializeField] private float focusDuration = 2f;

private bool hasIntroducedWisp;

[Header("Interaction Tooltip")]
[SerializeField] private float tooltipDelay = 0.5f;
[SerializeField] private float stationaryThreshold = 0.1f;

private float stationaryTimer;

    private RaycastHit2D[] groundHits = new RaycastHit2D[8];
    private Rigidbody2D rb;

    private PlayerController followTarget;
    private bool isFollowing;

    private HashSet<PlayerController> nearbyPlayers =
        new HashSet<PlayerController>();
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    private void FixedUpdate()
    {
        if (!isFollowing || followTarget == null)
            return;

        FollowPlayer();
    }
    private void Update()
{
    if (!isFollowing || followTarget == null)
    {
        stationaryTimer = 0f;
        return;
    }

    Rigidbody2D playerRb =
        followTarget.GetComponent<Rigidbody2D>();

    if (playerRb == null)
        return;

    bool isMoving =
        playerRb.linearVelocity.sqrMagnitude >
        stationaryThreshold * stationaryThreshold;

    if (isMoving)
    {
        stationaryTimer = 0f;
    }
    else
    {
        stationaryTimer += Time.deltaTime;
    }
}

    /*
     * INTERACTION
     */

    
public void Interact()
{
    foreach (PlayerController player in nearbyPlayers)
    {
        // Find the currently controlled cat
        if (player == null || !player.isActiveAndEnabled)
            continue;

        // Reset tooltip timer
        stationaryTimer = 0f;

        if (isFollowing && followTarget == player)
        {
            // Drop off the wisp
            isFollowing = false;
            followTarget = null;

            Debug.Log("Wisp stopped following.");
        }
        else
        {
            // Recruit or transfer the wisp
            followTarget = player;
            isFollowing = true;

            // Introduce the first lantern once
            if (!hasIntroducedWisp &&
                catSwitcher != null &&
                firstLanternFocus != null)
            {
                hasIntroducedWisp = true;

                catSwitcher.PanToTarget(
                    firstLanternFocus,
                    focusDuration
                );
            }

            Debug.Log("Wisp is following " + player.name);
        }

        return;
    }
}

public bool IsFollowingPlayer(PlayerController player)
{
    return isFollowing && followTarget == player;
}

public bool ShouldShowTooltip(PlayerController player)
{
    // Show normally when recruiting or transferring
    // the wisp to another cat
    if (!IsFollowingPlayer(player))
        return true;

    // Only show when the followed cat has stopped
    return stationaryTimer >= tooltipDelay;
}
    /*
     * MOVEMENT
     */

    private void FollowPlayer()
    {
        Vector2 targetPosition = followTarget.transform.position;

        targetPosition.y += verticalOffset;

        Vector2 direction = targetPosition - rb.position;

        float distance = direction.magnitude;

        if (distance <= followDistance)
            return;

        direction.Normalize();

        float moveDistance = Mathf.Min(
            followSpeed * Time.fixedDeltaTime,
            distance - followDistance
        );

        // Check for obstacles in the direction of movement
        float allowedDistance = CheckGround(
            direction,
            moveDistance
        );

        // Move normally if the path is clear
        if (allowedDistance >= moveDistance)
        {
            rb.MovePosition(
                rb.position + direction * moveDistance
            );

            return;
        }

        // Try moving vertically if the direct path is blocked
        // This helps the wisp float around obstacles
        if (Mathf.Abs(direction.y) > 0.01f)
        {
            Vector2 verticalDirection =
                new Vector2(0f, Mathf.Sign(direction.y));

            float verticalDistance = CheckGround(
                verticalDirection,
                moveDistance
            );

            if (verticalDistance > 0.001f)
            {
                rb.MovePosition(
                    rb.position +
                    verticalDirection * verticalDistance
                );

                return;
            }
        }

        // Try moving horizontally instead
        if (Mathf.Abs(direction.x) > 0.01f)
        {
            Vector2 horizontalDirection =
                new Vector2(Mathf.Sign(direction.x), 0f);

            float horizontalDistance = CheckGround(
                horizontalDirection,
                moveDistance
            );

            if (horizontalDistance > 0.001f)
            {
                rb.MovePosition(
                    rb.position +
                    horizontalDirection * horizontalDistance
                );

                return;
            }
        }

        // Stop before hitting an obstacle
        rb.MovePosition(
            rb.position + direction * allowedDistance
        );
    }
    private float CheckGround(
        Vector2 direction,
        float moveDistance)
    {
        ContactFilter2D filter = new ContactFilter2D();

        filter.SetLayerMask(groundLayer);
        filter.useTriggers = false;

        int hitCount = physicalCollider.Cast(
            direction,
            filter,
            groundHits,
            moveDistance + collisionPadding
        );

        float allowedDistance = moveDistance;

        for (int i = 0; i < hitCount; i++)
        {
            float safeDistance = Mathf.Max(
                0f,
                groundHits[i].distance - collisionPadding
            );

            allowedDistance = Mathf.Min(
                allowedDistance,
                safeDistance
            );
        }

        return allowedDistance;
    }
    /*
     * PLAYER DETECTION
     */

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
        }
    }
}