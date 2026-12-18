using UnityEngine;
using System.Collections;
using System.Collections.Generic;
public class PlayerCombat : MonoBehaviour
{
    public Transform attackPoint;
    public float attackRange = 1f;
    public LayerMask enemyLayer;
    public int damage = 1;
    public float knockbackForce = 50f;
    public float knockbackTime = 0.15f;
    public float stunTime = 0.3f;


    public Animator anim;
    public float cooldown = 1f;
    private float timer;

    private void Update()
    {
        if (timer > 0)
        {
            timer -= Time.deltaTime;
        }
    }
    public void Attack()
    {
        if (timer <= 0)
        {
            anim.SetBool("isAttacking", true);



            timer = cooldown;
        }
    }

    public void DealDamage()
    {
        Collider2D[] enemies = Physics2D.OverlapCircleAll(
            attackPoint.position,
            attackRange,
            enemyLayer
        );

        foreach (Collider2D enemy in enemies)
        {
            GhostHealth health =
                enemy.GetComponentInParent<GhostHealth>();

            GhostKnockback knockback =
                enemy.GetComponentInParent<GhostKnockback>();

            if (health == null || health.currentHealth <= 0)
                continue;

            int previousHealth = health.currentHealth;

            health.ChangeHealth(-damage);

            if (health.currentHealth < previousHealth)
            {
                if (SoundManager.Instance != null)
                {
                    SoundManager.Instance.PlayAttackSound();
                }

                if (knockback != null &&
                    health.currentHealth > 0)
                {
                    knockback.Knockback(
                        transform,
                        knockbackForce,
                        knockbackTime,
                        stunTime
                    );
                }

                Debug.Log("Damaged enemy: " + enemy.name);

                return;
            }
        }
    }

    public void FinishAttacking()
    {
        anim.SetBool("isAttacking", false);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }
}
