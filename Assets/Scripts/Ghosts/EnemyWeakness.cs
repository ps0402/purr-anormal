using UnityEngine;

public class EnemyWeakness : MonoBehaviour
{
    [Header("Wisp Reference")]
    [SerializeField] private WispFollower wisp;

    [Header("Weakness Settings")]
    [SerializeField] private float weaknessRadius = 3f;
    [SerializeField] private float speedMultiplier = 0.5f;
    [SerializeField] private float damageMultiplier = 0.33f;
    [SerializeField] private float incomingDamageMultiplier = 2f;
    [SerializeField] private float cooldownMultiplier = 2f;

    [Header("Visual Feedback")]
    [SerializeField] private Color weakenedColor =
        new Color(0.65f, 1f, 0.65f, 1f);

    [SerializeField] private bool isWeakened;

    private GhostMovement ghostMovement;
    private S_Enemy spiderMovement;
    private SpriteRenderer spriteRenderer;

    private float originalSpeed;
    private float originalCooldown;
    private Color originalColor;

    public bool IsWeakened => isWeakened;

    private void Awake()
    {
        ghostMovement = GetComponent<GhostMovement>();
        spiderMovement = GetComponent<S_Enemy>();

        spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        if (ghostMovement != null)
        {
            originalSpeed = ghostMovement.speed;
            originalCooldown = ghostMovement.attackCooldown;
        }
        else if (spiderMovement != null)
        {
            originalSpeed = spiderMovement.speed;
            originalCooldown = spiderMovement.attackCooldown;
        }

        if (spriteRenderer != null)
        {
            originalColor = spriteRenderer.color;
        }
    }

    private void Start()
    {
        if (wisp == null)
        {
            wisp = FindAnyObjectByType<WispFollower>();
        }
    }

    private void Update()
    {
        bool withinRange =
            wisp != null &&
            wisp.isActiveAndEnabled &&
            Vector2.Distance(
                transform.position,
                wisp.transform.position
            ) <= weaknessRadius;

        SetWeakened(withinRange);
    }

    public void SetWeakened(bool weakened)
    {
        if (isWeakened == weakened)
            return;

        isWeakened = weakened;

        float currentSpeed = weakened
            ? originalSpeed * speedMultiplier
            : originalSpeed;

        float currentCooldown = weakened
            ? originalCooldown * cooldownMultiplier
            : originalCooldown;

        if (ghostMovement != null)
        {
            ghostMovement.speed = currentSpeed;
            ghostMovement.attackCooldown = currentCooldown;
        }

        if (spiderMovement != null)
        {
            spiderMovement.speed = currentSpeed;
            spiderMovement.attackCooldown = currentCooldown;
        }

        if (spriteRenderer != null)
        {
            spriteRenderer.color = weakened
                ? weakenedColor
                : originalColor;
        }
    }

    public int GetOutgoingDamage(int baseDamage)
    {
        if (!isWeakened)
            return baseDamage;

        return Mathf.Max(
            1,
            Mathf.RoundToInt(baseDamage * damageMultiplier)
        );
    }

    public int GetIncomingDamage(int baseDamage)
    {
        if (!isWeakened)
            return baseDamage;

        return Mathf.RoundToInt(
            baseDamage * incomingDamageMultiplier
        );
    }

    private void OnDisable()
    {
        SetWeakened(false);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;

        Gizmos.DrawWireSphere(
            transform.position,
            weaknessRadius
        );
    }
}