
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    private GameOverManager gameOverManager;

    [Header("Hit Effects")]
    [SerializeField] private GameObject hitEffect;
    [SerializeField] private Vector2 hitEffectOffset;

    private void Start()
    {
        gameOverManager =
            FindAnyObjectByType<GameOverManager>();
    }


    public void ChangeHealth(
        int amount, Transform attacker = null)
    {
        if (gameOverManager != null)
        {
            if (amount < 0)
            {
                PlayHitEffect(attacker);

                if (SoundManager.Instance != null)
                {
                    SoundManager.Instance.PlayDamageSound();
                }
            }

            gameOverManager.ChangeLives(amount);
        }
        else
        {
            Debug.LogError("GameOverManager not found!");
        }
    }


    private void PlayHitEffect(Transform attacker)
    {
        if (hitEffect == null)
            return;

        bool attackedFromRight = false;

        if (attacker != null)
        {
            attackedFromRight =
                attacker.position.x > transform.position.x;
        }

        Vector3 offset = hitEffectOffset;

        if (attackedFromRight)
        {
            offset.x *= -1;
        }

        Vector3 spawnPosition =
            transform.position + offset;

        GameObject effect = Instantiate(
            hitEffect,
            spawnPosition,
            Quaternion.identity
        );

        SpriteRenderer effectRenderer =
            effect.GetComponent<SpriteRenderer>();

        if (effectRenderer != null)
        {
            effectRenderer.flipX = attackedFromRight;
        }
    }
}
