using UnityEngine;

public class S_EnemyCombat : MonoBehaviour
{
    [SerializeField] private int damage = 1;

    public Transform attackPoint;
    public float attackRange;
    public float knockbackForce;
    public float stunTime;
    public LayerMask playerLayer;

    private EnemyWeakness enemyWeakness;

    private void Awake()
    {
        enemyWeakness = GetComponent<EnemyWeakness>();
    }

    public void Attack()
    {
        if (!isActiveAndEnabled)
            return;

        int actualDamage = damage;

        if (enemyWeakness != null)
        {
            actualDamage =
                enemyWeakness.GetOutgoingDamage(damage);
        }

        Collider2D[] hits = Physics2D.OverlapCircleAll(
            attackPoint.position,
            attackRange,
            playerLayer
        );

        foreach (Collider2D hit in hits)
        {
            PlayerHealth health =
                hit.GetComponentInParent<PlayerHealth>();

            PlayerController controller =
                hit.GetComponentInParent<PlayerController>();

            if (health != null && controller != null)
            {
                health.ChangeHealth(
                    -actualDamage,
                    transform
                );

                controller.Knockback(
                    transform,
                    knockbackForce,
                    stunTime
                );

                return;
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (attackPoint == null)
            return;

        Gizmos.color = Color.magenta;

        Gizmos.DrawWireSphere(
            attackPoint.position,
            attackRange
        );
    }
}