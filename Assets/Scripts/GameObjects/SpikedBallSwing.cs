using UnityEngine;

public class SpikedBallSwing : MonoBehaviour
{
    [Header("Pivot")]
    [SerializeField] private Transform swingPivot;

    [Header("Swing Settings")]
    [SerializeField] private float swingAngle = 45f;
    [SerializeField] private float swingSpeed = 2f;

    private Rigidbody2D rb;
    private Vector2 startingOffset;
    private float startingRotation;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        if (swingPivot == null)
        {
            Debug.LogError("Swing Pivot is missing!");
            enabled = false;
            return;
        }

        startingOffset = rb.position -
                         (Vector2)swingPivot.position;

        startingRotation = rb.rotation;
    }

    private void FixedUpdate()
    {
        float angle = Mathf.Sin(Time.fixedTime * swingSpeed)
                      * swingAngle;

        Vector2 rotatedOffset =
            Quaternion.Euler(0f, 0f, angle) * startingOffset;

        Vector2 targetPosition =
            (Vector2)swingPivot.position + rotatedOffset;

        rb.MovePosition(targetPosition);
        rb.MoveRotation(startingRotation + angle);
    }
}