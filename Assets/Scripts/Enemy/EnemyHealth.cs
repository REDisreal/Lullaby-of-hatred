
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] private float maxHealth = 30f;
    [SerializeField] private GameObject bookPrefab;

    private float currentHealth;

    private float sorrowMarkTimer;
    private float playerDamageMultiplier = 1f;

    private bool isDead;

    public bool IsDead => isDead;

    private void Awake()
    {
        currentHealth = maxHealth;
    }

    private void Update()
    {
        if (sorrowMarkTimer > 0f)
        {
            sorrowMarkTimer -= Time.deltaTime;

            if (sorrowMarkTimer <= 0f)
            {
                sorrowMarkTimer = 0f;
                playerDamageMultiplier = 1f;
            }
        }
    }

    public void TakeDamage(float amount)
    {
        if (isDead) return;

        currentHealth -= amount;

        if (currentHealth <= 0f)
            Die();
    }

    public void TakePlayerDamage(float amount)
    {
        TakeDamage(amount * playerDamageMultiplier);
    }

    public void ApplySorrowMark(float duration, float bonus)
    {
        if (isDead) return;

        sorrowMarkTimer = duration;
        playerDamageMultiplier = 1f + bonus;
    }

    private void Die()
    {
        if (isDead) return;

        isDead = true;

        if (bookPrefab != null)
        {
            Instantiate(
                bookPrefab,
                transform.position,
                Quaternion.identity
            );
        }

        Destroy(gameObject);
    }
}
