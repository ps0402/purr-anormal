using UnityEngine;
using System.Collections.Generic;

public class SharedPlatformController : MonoBehaviour
{
    public enum MovementDirection
    {
        Up,
        Down
    }

    [Header("Platform Movement")]
    [SerializeField] private MovementDirection direction =
        MovementDirection.Down;

    [SerializeField] private float movementDistance = 3f;
    [SerializeField] private float movementSpeed = 2f;

    [Header("Button State")]
    [SerializeField] private bool isPressed;

    private Vector3 startingPosition;
    private Rigidbody2D rb;

    private HashSet<ButtonController> activeButtons = new();

    private void Awake()
    {
        startingPosition = transform.position;
        rb = GetComponent<Rigidbody2D>();
    }

    public void SetButtonState(
        ButtonController button, bool pressed)
    {
        if (pressed)
        {
            activeButtons.Add(button);
        }
        else
        {
            activeButtons.Remove(button);
        }
    }

    private void FixedUpdate()
    {
        activeButtons.RemoveWhere(button =>
            button == null ||
            !button.isActiveAndEnabled
        );

        isPressed = activeButtons.Count > 0;

        Vector3 targetPosition = startingPosition;

        if (isPressed)
        {
            Vector3 moveDirection =
                direction == MovementDirection.Up
                    ? Vector3.up
                    : Vector3.down;

            targetPosition +=
                moveDirection * movementDistance;
        }

        if (rb != null)
        {
            Vector2 nextPosition = Vector2.MoveTowards(
                rb.position,
                (Vector2)targetPosition,
                movementSpeed * Time.fixedDeltaTime
            );

            rb.MovePosition(nextPosition);
        }
        else
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                targetPosition,
                movementSpeed * Time.fixedDeltaTime
            );
        }
    }
}