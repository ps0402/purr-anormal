using System;
using System.Collections;
using UnityEngine;
using UnityEngine.XR;

public class GhostMovement : MonoBehaviour
{
    public float speed;
    public float attackRange = 2f;
    public float attackCooldown = 2f;
    public float playerDetectRange = 5f;
    public Transform detectionPoint;
    public LayerMask playerLayer;

    private float attackCooldownTimer;
    private int facingDirection = -1;
    private GhostState ghostState; // keeps track of current state 

    private Rigidbody2D rb;
    private Transform player;
    private Animator anim;

    [Header("Idle Patrol")]
    private Coroutine patrolPauseRoutine;
    public Vector2[] patrolPoints;
    public float pauseDuration = 1.5f;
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
        return;
    }

    // Start at the first patrol point
    currentPatrolIndex = 0;
    target = patrolPoints[currentPatrolIndex];

    ChangeState(GhostState.Idle);
}

    void Update()
{
    if (ghostState == GhostState.Knockback ||
        ghostState == GhostState.Dead)
        return;

    CheckForPlayer();

    if (attackCooldownTimer > 0)
    {
        attackCooldownTimer -= Time.deltaTime;
    }

    if (ghostState == GhostState.Chasing)
    {
        Chase();
    }
    else if (ghostState == GhostState.Attacking)
    {
        rb.linearVelocity = Vector2.zero;
    }
    else if (ghostState == GhostState.Idle)
    {
        Patrol();
    }
}
private void Patrol()
{
    if (isPaused)
    {
        rb.linearVelocity = Vector2.zero;
        return;
    }

    // Check if the ghost reached its destination
    if (Vector2.Distance(transform.position, target) < 0.1f)
    {
        rb.linearVelocity = Vector2.zero;

        if (patrolPauseRoutine == null)
        {
            patrolPauseRoutine = StartCoroutine(SetPatrolPoints());
        }

        return;
    }

    // Move toward the target
    Vector2 direction =
        (target - (Vector2)transform.position).normalized;

    // Face the direction of movement
    if (direction.x < 0 && facingDirection == 1 ||
        direction.x > 0 && facingDirection == -1)
    {
        Flip();
    }

    rb.linearVelocity = direction * speed;
}


    private void Chase()
    {

        if (player.position.x > transform.position.x && facingDirection == -1 ||
            player.position.x < transform.position.x && facingDirection == 1)
        {
            Flip();
        }
        Vector2 direction = (player.position - transform.position).normalized;
        rb.linearVelocity = direction * speed;

    }

    private void Flip()
    {
        facingDirection *= -1;
        //flip enemy graphic
        transform.localScale = new Vector3(transform.localScale.x * -1, transform.localScale.y, transform.localScale.z);
    }

    private void CheckForPlayer()
{
    Collider2D[] hits = Physics2D.OverlapCircleAll(
        detectionPoint.position,
        playerDetectRange,
        playerLayer
    );

    if (hits.Length > 0)
    {
        player = hits[0].transform;

        float distance = Vector2.Distance(
            transform.position,
            player.position
        );

        if (distance < attackRange && attackCooldownTimer <= 0)
        {
            attackCooldownTimer = attackCooldown;
            ChangeState(GhostState.Attacking);
        }
        else if (distance > attackRange &&
                 ghostState != GhostState.Attacking)
        {
            ChangeState(GhostState.Chasing);
        }
    }
    else
    {
        player = null;

        if (ghostState != GhostState.Idle)
        {
            ChangeState(GhostState.Idle);
        }
    }
}
    
    IEnumerator SetPatrolPoints()
{
    isPaused = true;

    rb.linearVelocity = Vector2.zero;

    // Switch from idle animation to pause animation
    anim.SetBool("isIdle", false);
    anim.SetBool("isPaused", true);

    yield return new WaitForSeconds(pauseDuration);

    // Move to the next patrol point
    currentPatrolIndex =
        (currentPatrolIndex + 1) % patrolPoints.Length;

    target = patrolPoints[currentPatrolIndex];

    isPaused = false;

    // Switch back to idle animation
    anim.SetBool("isPaused", false);
    anim.SetBool("isIdle", true);

    patrolPauseRoutine = null;
}
    

    public void ChangeState(GhostState newState)
    {
        if (ghostState == newState)
    return;

if (newState != GhostState.Idle && patrolPauseRoutine != null)
{
    StopCoroutine(patrolPauseRoutine);
    patrolPauseRoutine = null;

    isPaused = false;
    anim.SetBool("isPaused", false);
}
        //end current animation
        if (ghostState == GhostState.Idle)
        {
            anim.SetBool("isIdle", false);
        }
        else if (ghostState == GhostState.Chasing)
        {
            anim.SetBool("isChasing", false);
        }
        else if (ghostState == GhostState.Attacking)
        {
            anim.SetBool("isAttacking", false);
        }
        else if (ghostState == GhostState.Dead)
        {
            anim.SetBool("isDead", false);
        }
        else if (ghostState == GhostState.Knockback)
        {
            anim.SetBool("isDamaged", false);
        }

        //update current state
        ghostState = newState;


        //update to new animation
        if (ghostState == GhostState.Idle)
        {
            anim.SetBool("isIdle", true);
        }
        else if (ghostState == GhostState.Chasing)
        {
            anim.SetBool("isChasing", true);
        }
        else if (ghostState == GhostState.Attacking)
        {
            anim.SetBool("isAttacking", true);
        }
        else if (ghostState == GhostState.Dead)
        {
            anim.SetBool("isDead", true);
        }
        else if (ghostState == GhostState.Knockback)
        {
            anim.SetBool("isDamaged", true);
        }

    }

   private void OnDrawGizmosSelected()
{
    // Player detection range
    if (detectionPoint != null)
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(
            detectionPoint.position,
            playerDetectRange
        );
    }

    if (patrolPoints == null || patrolPoints.Length == 0)
        return;

    // Patrol points and route
    Gizmos.color = Color.yellow;

    for (int i = 0; i < patrolPoints.Length; i++)
    {
        Gizmos.DrawWireSphere(patrolPoints[i], 0.2f);

        int nextIndex = (i + 1) % patrolPoints.Length;

        Gizmos.DrawLine(
            patrolPoints[i],
            patrolPoints[nextIndex]
        );

#if UNITY_EDITOR
        UnityEditor.Handles.Label(
            (Vector3)patrolPoints[i] + Vector3.up * 0.3f,
            "Point " + i
        );
#endif
    }

    // Current destination
    if (Application.isPlaying)
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(transform.position, target);
        Gizmos.DrawWireSphere(target, 0.35f);
    }
}
}

public enum GhostState
{
    Idle,
    Chasing,
    Attacking,
    Dead,
    Knockback
}