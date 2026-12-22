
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

    private int level;
    private float invulnerabilityTimer;
    private float speedBoostTimer;

    public bool IsInvulnerable => invulnerabilityTimer > 0f;

    public float SpeedMultiplier =>
        speedBoostTimer > 0f ? speedBoostMultiplier : 1f;

    public int Level => level;

    private void Update()
    {
        if (invulnerabilityTimer > 0f)
            invulnerabilityTimer -= Time.deltaTime;

        if (speedBoostTimer > 0f)
            speedBoostTimer -= Time.deltaTime;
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

        invulnerabilityTimer = invulnerabilityDuration;
        speedBoostTimer = speedBoostDuration;

        Debug.Log("Mask: Block thành công!");

        return true;
    }
}
