using UnityEngine;

public class GhostHealth : MonoBehaviour
{
    public int currentHealth;
    public int maxHealth;

    private GhostMovement ghostMovement;
    private S_Enemy spiderMovement;
    private Rigidbody2D rb;

    private EnemyWeakness enemyWeakness;

    private bool isDead;

    private void Start()
    {
        currentHealth = maxHealth;

        ghostMovement = GetComponent<GhostMovement>();
        spiderMovement = GetComponent<S_Enemy>();
        rb = GetComponent<Rigidbody2D>();

        enemyWeakness = GetComponent<EnemyWeakness>();
    }

    public void ChangeHealth(int amount)
    {
        if (isDead)
            return;

        // Increase incoming damage when weakened
        if (amount < 0 && enemyWeakness != null)
        {
            amount = -enemyWeakness.GetIncomingDamage(-amount);
        }

        currentHealth += amount;

        currentHealth = Mathf.Clamp(
            currentHealth,
            0,
            maxHealth
        );

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        isDead = true;

        // Remove weakened state
        if (enemyWeakness != null)
        {
            enemyWeakness.enabled = false;
        }

        // Trigger ghost death animation
        if (ghostMovement != null)
        {
            ghostMovement.ChangeState(GhostState.Dead);
        }

        // Trigger spider death animation
        if (spiderMovement != null)
        {
            spiderMovement.ChangeState(EnemyState.Dead);
        }

        // Stop movement
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
        }

        // Prevent further attacks
        GhostCombat ghostCombat = GetComponent<GhostCombat>();

        if (ghostCombat != null)
            ghostCombat.enabled = false;

        S_EnemyCombat s_EnemyCombat =
            GetComponent<S_EnemyCombat>();

        if (s_EnemyCombat != null)
            s_EnemyCombat.enabled = false;
    }

    public void FinishDeath()
    {
        gameObject.SetActive(false);
    }
}