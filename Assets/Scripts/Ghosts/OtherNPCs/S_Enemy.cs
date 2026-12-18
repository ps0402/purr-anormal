
using System.Collections;
using UnityEngine;

public class S_Enemy : MonoBehaviour
{
    public float speed = 3f;
    public float attackRange = 1f;
    public float attackCooldown = 2f;
    public float attackDuration = 0.6f;
    public float playerDetectRange = 1f;
    public Transform detectionPoint;
    public LayerMask playerLayer;

    private float attackCooldownTimer;
    private float attackTimer;

    private int facingDirection = -1;
    private EnemyState enemyState;

    private Rigidbody2D rb;
    private Transform player;
    private Animator anim;

    [Header("Idle Patrol")]
    public Vector2[] patrolPoints;
    public float pauseDuration = 1.5f;

    private Coroutine patrolPauseRoutine;
    private bool isPaused;
    private int currentPatrolIndex;
    private Vector2 target;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();

        if (patrolPoints == null || patrolPoints.Length == 0)
        {
            Debug.LogError("No patrol points assigned!");
            enabled = false;
            return;
        }

        if (detectionPoint == null)
        {
            Debug.LogError("Detection Point is missing!");
            enabled = false;
            return;
        }

        currentPatrolIndex = 0;
        target = patrolPoints[currentPatrolIndex];

        enemyState = EnemyState.Idle;
        anim.SetBool("isIdle", true);
    }

    void Update()
    {
        if (enemyState == EnemyState.Knockback ||
            enemyState == EnemyState.Dead)
            return;

        // Update cooldown independently of movement
        if (attackCooldownTimer > 0)
        {
            attackCooldownTimer -= Time.deltaTime;
        }

        // Finish the current attack
        if (enemyState == EnemyState.Attacking)
        {
            StopMovement();

            attackTimer -= Time.deltaTime;

            if (attackTimer <= 0)
            {
                ChangeState(EnemyState.Idle);
            }

            return;
        }

        CheckForPlayer();
    }

    private void FixedUpdate()
    {
        if (enemyState == EnemyState.Idle)
        {
            Patrol();
        }
        else if (enemyState == EnemyState.Attacking)
        {
            StopMovement();
        }
    }

    private void Patrol()
    {
        if (isPaused)
        {
            StopMovement();
            return;
        }

        // Only check horizontal distance
        float distanceX = target.x - rb.position.x;

        if (Mathf.Abs(distanceX) < 0.1f)
        {
            StopMovement();

            if (patrolPauseRoutine == null)
            {
                patrolPauseRoutine =
                    StartCoroutine(SetPatrolPoints());
            }

            return;
        }

        float direction = Mathf.Sign(distanceX);

        // Face the direction of movement
        if ((direction < 0 && facingDirection == 1) ||
            (direction > 0 && facingDirection == -1))
        {
            Flip();
        }

        // Move horizontally while preserving gravity
        rb.linearVelocity = new Vector2(
            direction * speed,
            rb.linearVelocity.y
        );
    }

    private void StopMovement()
    {
        rb.linearVelocity = new Vector2(
            0f,
            rb.linearVelocity.y
        );
    }

    private void Flip()
    {
        facingDirection *= -1;

        transform.localScale = new Vector3(
            transform.localScale.x * -1,
            transform.localScale.y,
            transform.localScale.z
        );
    }

    private void CheckForPlayer()
{
    if (attackCooldownTimer > 0)
        return;

    Collider2D[] hits = Physics2D.OverlapCircleAll(
        detectionPoint.position,
        playerDetectRange,
        playerLayer
    );

    player = null;

    foreach (Collider2D hit in hits)
    {
        Vector2 closestPoint =
            hit.ClosestPoint(detectionPoint.position);

        float distance = Vector2.Distance(
            detectionPoint.position,
            closestPoint
        );

        if (distance <= attackRange)
        {
            player = hit.transform;

            float direction =
                player.position.x - transform.position.x;

            if ((direction > 0 && facingDirection == -1) ||
                (direction < 0 && facingDirection == 1))
            {
                Flip();
            }

            attackCooldownTimer = attackCooldown;
            attackTimer = attackDuration;

            ChangeState(EnemyState.Attacking);
            StopMovement();

            Debug.Log("Spider detected player and is attacking!");

            return;
        }
    }
}

    private IEnumerator SetPatrolPoints()
    {
        isPaused = true;

        StopMovement();

        anim.SetBool("isIdle", false);
        anim.SetBool("isPaused", true);

        yield return new WaitForSeconds(pauseDuration);

        currentPatrolIndex =
            (currentPatrolIndex + 1) % patrolPoints.Length;

        target = patrolPoints[currentPatrolIndex];

        isPaused = false;

        anim.SetBool("isPaused", false);
        anim.SetBool("isIdle", true);

        patrolPauseRoutine = null;
    }

    public void ChangeState(EnemyState newState)
    {
        if (enemyState == newState)
            return;

        if (newState != EnemyState.Idle &&
            patrolPauseRoutine != null)
        {
            StopCoroutine(patrolPauseRoutine);

            patrolPauseRoutine = null;
            isPaused = false;

            anim.SetBool("isPaused", false);
        }

        // Reset previous animation parameters
        anim.SetBool("isIdle", false);
        anim.SetBool("isAttacking", false);
        anim.SetBool("isDead", false);
        anim.SetBool("isDamaged", false);

        enemyState = newState;

        // Set new animation parameters
        if (enemyState == EnemyState.Idle)
        {
            anim.SetBool("isIdle", true);
        }
        else if (enemyState == EnemyState.Attacking)
        {
            anim.SetBool("isAttacking", true);
        }
        else if (enemyState == EnemyState.Dead)
        {
            anim.SetBool("isDead", true);
            StopMovement();
        }
        else if (enemyState == EnemyState.Knockback)
        {
            anim.SetBool("isDamaged", true);
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (detectionPoint == null)
            return;

        Gizmos.color = Color.red;

        Gizmos.DrawWireSphere(
            detectionPoint.position,
            playerDetectRange
        );

        Gizmos.color = Color.yellow;

        Gizmos.DrawWireSphere(
            detectionPoint.position,
            attackRange
        );
    }
}

public enum EnemyState
{
    Idle,
    Attacking,
    Dead,
    Knockback
}
