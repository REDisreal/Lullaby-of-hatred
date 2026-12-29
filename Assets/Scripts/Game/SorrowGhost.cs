using System.Collections.Generic;
using UnityEngine;

public class SorrowGhost : MonoBehaviour
{
    private enum GhostState
    {
        Orbit,
        Attack,
        Return
    }

    [Header("Ghost Visual")]
    [SerializeField] private Transform ghostVisual;

    [Header("Orbit")]
    [SerializeField] private float orbitRadius = 1.2f;
    [SerializeField] private float orbitSpeed = 120f;

    [Header("Attack")]
    [SerializeField] private float detectionRadius = 6f;
    [SerializeField] private float attackSpeed = 12f;
    [SerializeField] private float attackInterval = 2f;
    [SerializeField] private LayerMask enemyLayer;

    [Header("Damage")]
    [SerializeField] private float level1DamageMultiplier = 1f;
    [SerializeField] private float level2DamageMultiplier = 2f;
    [SerializeField] private float markDuration = 4f;
    [SerializeField] private float markDamageBonus = 0.2f;

    private PlayerAttack playerAttack;

    private GhostState currentState = GhostState.Orbit;
    private EnemyHealth target;

    private int level;
    private float orbitAngle;
    private float attackTimer;
    private float damageMultiplier = 1f;

    private void Awake()
    {
        playerAttack = GetComponent<PlayerAttack>();

        if (ghostVisual != null)
            ghostVisual.gameObject.SetActive(false);
    }

    public void SetLevel(int newLevel)
    {
        level = Mathf.Clamp(newLevel, 0, 3);

        if (level == 0)
        {
            if (ghostVisual != null)
                ghostVisual.gameObject.SetActive(false);

            return;
        }

        if (ghostVisual != null)
            ghostVisual.gameObject.SetActive(true);

        damageMultiplier = level >= 2
            ? level2DamageMultiplier
            : level1DamageMultiplier;

        attackInterval = level >= 2 ? 1.5f : 2f;

        currentState = GhostState.Orbit;
        target = null;
    }

    private void Update()
    {
        if (level <= 0 || ghostVisual == null)
            return;

        switch (currentState)
        {
            case GhostState.Orbit:
                UpdateOrbit();
                break;

            case GhostState.Attack:
                UpdateAttack();
                break;

            case GhostState.Return:
                UpdateReturn();
                break;
        }
    }

    private Vector3 GetOrbitPosition()
    {
        orbitAngle += orbitSpeed * Time.deltaTime;

        float radians = orbitAngle * Mathf.Deg2Rad;

        Vector3 offset = new Vector3(
            Mathf.Cos(radians),
            Mathf.Sin(radians),
            0f
        ) * orbitRadius;

        return transform.position + offset;
    }

    private void UpdateOrbit()
    {
        ghostVisual.position = GetOrbitPosition();

        attackTimer -= Time.deltaTime;

        if (attackTimer <= 0f)
        {
            FindTarget();
        }
    }

    private void FindTarget()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(
            transform.position,
            detectionRadius,
            enemyLayer
        );

        List<EnemyHealth> enemies = new List<EnemyHealth>();

        foreach (Collider2D hit in hits)
        {
            EnemyHealth enemy = hit.GetComponentInParent<EnemyHealth>();

            if (enemy == null || enemy.IsDead)
                continue;

            if (!enemies.Contains(enemy))
                enemies.Add(enemy);
        }

        if (enemies.Count == 0)
            return;

        target = enemies[Random.Range(0, enemies.Count)];
        currentState = GhostState.Attack;
    }

    private void UpdateAttack()
    {
        if (target == null || target.IsDead)
        {
            target = null;
            currentState = GhostState.Return;
            return;
        }

        ghostVisual.position = Vector2.MoveTowards(
            ghostVisual.position,
            target.transform.position,
            attackSpeed * Time.deltaTime
        );

        float distance = Vector2.Distance(
            ghostVisual.position,
            target.transform.position
        );

        if (distance <= 0.2f)
        {
            AttackTarget();
        }
    }

    private void AttackTarget()
    {
        if (target != null && !target.IsDead)
        {
            float damage = (playerAttack != null ? playerAttack.CurrentDamage : 0f)
                           * damageMultiplier;

            // Ghost damage is treated as player-controlled damage,
            // so it receives the Sorrow Mark bonus consistently.
            target.TakePlayerDamage(damage);

            // Lv.3: apply the mark after the hit.
            if (level >= 3 && !target.IsDead)
            {
                target.ApplySorrowMark(
                    markDuration,
                    markDamageBonus
                );
            }
        }

        attackTimer = attackInterval;
        currentState = GhostState.Return;
        target = null;
    }

    private void UpdateReturn()
    {
        Vector3 orbitPosition = GetOrbitPosition();

        ghostVisual.position = Vector2.MoveTowards(
            ghostVisual.position,
            orbitPosition,
            attackSpeed * Time.deltaTime
        );

        if (Vector2.Distance(ghostVisual.position, orbitPosition) <= 0.15f)
        {
            currentState = GhostState.Orbit;
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.magenta;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
    }
}