using UnityEngine;
using TMPro;
using System.Collections;

public class SpeechBubble : MonoBehaviour
{
    public enum FacingMode
    {
        SpriteFlipX,
        TransformScale,
        AlwaysRight,
        AlwaysLeft
    }

    [Header("UI References")]
    [SerializeField] private TMP_Text bubbleText;
    [SerializeField] private RectTransform bubbleTail;

    [Header("Character References")]
    [SerializeField] private Transform target;
    [SerializeField] private Camera mainCamera;

    [Header("Active Cat Settings (Optional)")]
    [SerializeField] private bool followActiveCat;
    [SerializeField] private CatSwitcher catSwitcher;

    [Header("Bubble Position")]
    [SerializeField] private Vector3 worldOffset =
        new Vector3(0f, 1.5f, 0f);

    [SerializeField] private float horizontalOffset = 1.5f;

    [Header("Character Direction")]
    [SerializeField] private FacingMode facingMode =
        FacingMode.SpriteFlipX;

    [SerializeField] private bool reverseFacingDirection;

    [Header("Tail Settings")]
    [SerializeField] private float tailHorizontalOffset = 100f;
    [SerializeField] private float tailVerticalOffset = 6f;
    [SerializeField] private bool reverseTailDirection;

    private RectTransform bubbleRect;
    private Coroutine hideRoutine;

    private void Awake()
    {
        bubbleRect = GetComponent<RectTransform>();

        if (mainCamera == null)
            mainCamera = Camera.main;
    }

    private void LateUpdate()
    {
        if (followActiveCat && catSwitcher != null)
        {
            target = catSwitcher.ActiveCatTransform;
        }

        if (mainCamera == null)
            mainCamera = Camera.main;

        if (target == null ||
            mainCamera == null ||
            bubbleRect == null)
            return;

        UpdateBubblePosition();
    }

    private void UpdateBubblePosition()
    {
        bool facingLeft = IsFacingLeft();

        float direction = facingLeft ? -1f : 1f;

        Vector3 worldPosition =
            target.position + worldOffset;

        worldPosition.x += horizontalOffset * direction;

        Vector3 screenPosition =
            mainCamera.WorldToScreenPoint(worldPosition);

        RectTransform parentRect =
            bubbleRect.parent as RectTransform;

        if (screenPosition.z > 0 && parentRect != null)
        {
            if (RectTransformUtility
                .ScreenPointToLocalPointInRectangle(
                    parentRect,
                    screenPosition,
                    null,
                    out Vector2 localPoint))
            {
                bubbleRect.localPosition = new Vector3(
                    localPoint.x,
                    localPoint.y,
                    0f
                );
            }
        }

        bubbleRect.localScale = Vector3.one;

        if (bubbleTail != null)
        {
            bubbleTail.anchoredPosition = new Vector2(
                -tailHorizontalOffset * direction,
                tailVerticalOffset
            );

            float tailDirection =
                reverseTailDirection ? -direction : direction;

            bubbleTail.localScale = new Vector3(
                tailDirection,
                1f,
                1f
            );
        }
    }

    private bool IsFacingLeft()
    {
        if (target == null)
            return false;

        bool facingLeft = false;

        switch (facingMode)
        {
            case FacingMode.SpriteFlipX:

                SpriteRenderer sprite =
                    target.GetComponent<SpriteRenderer>();

                if (sprite == null)
                {
                    sprite =
                        target.GetComponentInChildren<SpriteRenderer>();
                }

                if (sprite != null)
                    facingLeft = sprite.flipX;

                break;

            case FacingMode.TransformScale:

                facingLeft = target.lossyScale.x < 0f;
                break;

            case FacingMode.AlwaysLeft:

                facingLeft = true;
                break;

            case FacingMode.AlwaysRight:

                facingLeft = false;
                break;
        }

        return reverseFacingDirection
            ? !facingLeft
            : facingLeft;
    }

    public void SetTarget(Transform newTarget)
    {
        if (this == null)
            return;

        target = newTarget;
        followActiveCat = false;
    }

    public void Show(string message, float duration = 0f)
    {
        // Protect against destroyed Unity objects
        if (this == null)
            return;

        gameObject.SetActive(true);

        if (bubbleText != null)
            bubbleText.text = message;

        CancelHideRoutine();

        if (duration > 0f && isActiveAndEnabled)
        {
            hideRoutine =
                StartCoroutine(HideAfterDelay(duration));
        }
    }

    public void Hide()
    {
        // Protect against destroyed Unity objects
        if (this == null)
            return;

        CancelHideRoutine();

        gameObject.SetActive(false);
    }

    private void CancelHideRoutine()
    {
        if (hideRoutine != null)
        {
            StopCoroutine(hideRoutine);
            hideRoutine = null;
        }
    }

    private IEnumerator HideAfterDelay(float duration)
    {
        yield return new WaitForSeconds(duration);

        hideRoutine = null;

        Hide();
    }

    private void OnDisable()
    {
        CancelHideRoutine();
    }
}