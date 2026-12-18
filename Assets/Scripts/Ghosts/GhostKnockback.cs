using System.Collections;
using UnityEngine;

public class GhostKnockback : MonoBehaviour
{
    private Rigidbody2D rb;
    private GhostMovement ghostMovement;
    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        ghostMovement = GetComponent<GhostMovement>();
    }
    public void Knockback(Transform playerTransform, float knockbackForce, float knockbackTime, float stunTime)
    {
        ghostMovement.ChangeState(GhostState.Knockback);
        StartCoroutine(StunTimer(knockbackTime, stunTime));
        Vector2 direction = (transform.position - playerTransform.position).normalized;
        rb.linearVelocity = direction * knockbackForce;
        Debug.Log("Knockback applied");

    }

    IEnumerator StunTimer(float knockbackTime, float stunTime)
    {
        yield return new WaitForSeconds(knockbackTime);
        rb.linearVelocity = Vector2.zero;
        yield return new WaitForSeconds(stunTime);
        ghostMovement.ChangeState(GhostState.Idle);
    }
}
