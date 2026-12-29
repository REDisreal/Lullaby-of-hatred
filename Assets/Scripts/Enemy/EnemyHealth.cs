
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] private float maxHealth = 30f;
    [SerializeField] private GameObject bookPrefab;

    [Header("Death Rewards")]
    [SerializeField] private bool isMiniBoss;
    [SerializeField] private bool isFinalBoss;
    [SerializeField] private GameObject goldBookPrefab;
    [SerializeField] private VictoryManager victoryManager;

    [Header("Sorrow Mark Effect")]
    [SerializeField] private GameObject sorrowMarkEffectPrefab;
    [SerializeField] private Vector3 markEffectOffset = new Vector3(0f, 0.8f, 0f);

    private float currentHealth;
    private float sorrowMarkTimer;
    private float playerDamageMultiplier = 1f;
    private bool isDead;

    private GameObject activeMarkEffect;

    public bool IsDead => isDead;

    private void Awake()
    {
        currentHealth = maxHealth;

        if (victoryManager == null)
            victoryManager = FindAnyObjectByType<VictoryManager>();
    }

    public void SetHealthMultiplier(float multiplier)
    {
        maxHealth *= multiplier;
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

                RemoveMarkEffect();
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

        if (activeMarkEffect == null && sorrowMarkEffectPrefab != null)
        {
            activeMarkEffect = Instantiate(
                sorrowMarkEffectPrefab,
                transform
            );

            activeMarkEffect.transform.localPosition = markEffectOffset;
        }
    }

    private void RemoveMarkEffect()
    {
        if (activeMarkEffect != null)
        {
            Destroy(activeMarkEffect);
            activeMarkEffect = null;
        }
    }

    private void Die()
    {
        if (isDead) return;

        isDead = true;

        if (isMiniBoss && goldBookPrefab != null)
        {
            Instantiate(goldBookPrefab, transform.position, Quaternion.identity);
        }

        if (isFinalBoss && victoryManager != null)
        {
            victoryManager.WinGame();
        }

        if (!isMiniBoss && !isFinalBoss && bookPrefab != null)
        {
            Instantiate(bookPrefab, transform.position, Quaternion.identity);
        }

        Destroy(gameObject);
    }
}
