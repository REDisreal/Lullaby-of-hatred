
using UnityEngine;

public class MaskPassive : MonoBehaviour
{
    [Header("Block")]
    [SerializeField, Range(0f, 1f)]
    private float blockChancePerLevel = 0.1f;

    [SerializeField] private float invulnerabilityDuration = 0.75f;

    [Header("Speed Boost")]
    [SerializeField] private float speedBoostMultiplier = 1.5f;
    [SerializeField] private float speedBoostDuration = 2f;

    [Header("Collision")]
    [SerializeField] private LayerMask enemyLayer;

    private int level;

    private float invulnerabilityTimer;
    private float speedBoostTimer;

    private int playerLayer;
    private bool originalCollisionState;
    private bool collisionIgnored;

    public bool IsInvulnerable => invulnerabilityTimer > 0f;

    public float SpeedMultiplier =>
        speedBoostTimer > 0f ? speedBoostMultiplier : 1f;

    private void Awake()
    {
        playerLayer = gameObject.layer;
    }

    private void Update()
    {
        if (invulnerabilityTimer > 0f)
        {
            invulnerabilityTimer -= Time.deltaTime;

            if (invulnerabilityTimer <= 0f)
            {
                invulnerabilityTimer = 0f;
                RestoreEnemyCollision();
            }
        }

        if (speedBoostTimer > 0f)
        {
            speedBoostTimer -= Time.deltaTime;
        }
    }

    public void SetLevel(int newLevel)
    {
        level = Mathf.Clamp(newLevel, 0, 3);
    }

    public bool TryBlockDamage()
    {
        if (level <= 0)
            return false;

        if (IsInvulnerable)
            return true;

        float chance = level * blockChancePerLevel;

        if (Random.value >= chance)
            return false;

        ActivateMask();

        return true;
    }

    private void ActivateMask()
    {
        invulnerabilityTimer = invulnerabilityDuration;
        speedBoostTimer = speedBoostDuration;

        IgnoreEnemyCollision();

        Debug.Log("Mask activated!");
    }

    private void IgnoreEnemyCollision()
    {
        if (collisionIgnored)
            return;

        // Lấy layer đầu tiên trong Enemy Layer
        int enemyLayerIndex = FirstLayerIndex(enemyLayer);

        if (enemyLayerIndex < 0)
        {
            Debug.LogWarning("Mask: Enemy Layer chưa được thiết lập!");
            return;
        }

        originalCollisionState =
            !Physics2D.GetIgnoreLayerCollision(
                playerLayer,
                enemyLayerIndex
            );

        Physics2D.IgnoreLayerCollision(
            playerLayer,
            enemyLayerIndex,
            true
        );

        collisionIgnored = true;
    }

    private void RestoreEnemyCollision()
    {
        if (!collisionIgnored)
            return;

        int enemyLayerIndex = FirstLayerIndex(enemyLayer);

        if (enemyLayerIndex >= 0)
        {
            Physics2D.IgnoreLayerCollision(
                playerLayer,
                enemyLayerIndex,
                !originalCollisionState
            );
        }

        collisionIgnored = false;
    }

    private int FirstLayerIndex(LayerMask mask)
    {
        for (int i = 0; i < 32; i++)
        {
            if ((mask.value & (1 << i)) != 0)
                return i;
        }

        return -1;
    }

    private void OnDisable()
    {
        RestoreEnemyCollision();
    }
}
