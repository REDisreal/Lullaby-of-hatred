using System.Collections.Generic;
using UnityEngine;

public class BossChargeAOE : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform player;
    [SerializeField] private EnemyChase enemyChase;

    [Header("Skill")]
    [SerializeField] private float detectionRadius = 3f;
    [SerializeField] private float chargeDuration = 2f;
    [SerializeField] private float attackRadius = 4f;
    [SerializeField] private float damage = 30f;
    [SerializeField] private float cooldown = 5f;

    private bool isCharging;
    private float chargeTimer;
    private float cooldownTimer;

    private void Awake()
    {
        if (enemyChase == null)
            enemyChase = GetComponent<EnemyChase>();

        if (player == null)
        {
            GameObject playerObject =
                GameObject.FindGameObjectWithTag("Player");

            if (playerObject != null)
                player = playerObject.transform;
        }
    }

    private void Update()
    {
        if (player == null) return;

        cooldownTimer -= Time.deltaTime;

        float distance = Vector2.Distance(
            transform.position,
            player.position
        );

        if (!isCharging &&
            distance <= detectionRadius &&
            cooldownTimer <= 0f)
        {
            StartCharge();
        }

        if (isCharging)
        {
            chargeTimer += Time.deltaTime;

            if (chargeTimer >= chargeDuration)
            {
                Explode();
            }
        }
    }

    private void StartCharge()
    {
        isCharging = true;
        chargeTimer = 0f;

        if (enemyChase != null)
            enemyChase.SetMovementPaused(true);

        Debug.Log("Boss đang gồng kỹ năng!");
    }

    private void Explode()
    {
        isCharging = false;
        cooldownTimer = cooldown;

        if (enemyChase != null)
            enemyChase.SetMovementPaused(false);

        Collider2D[] hits = Physics2D.OverlapCircleAll(
            transform.position,
            attackRadius
        );

        // One explosion should damage each PlayerHealth only once,
        // even if the player has multiple colliders.
        HashSet<PlayerHealth> hitPlayers = new HashSet<PlayerHealth>();

        foreach (Collider2D hit in hits)
        {
            PlayerHealth playerHealth =
                hit.GetComponentInParent<PlayerHealth>();

            if (playerHealth == null) continue;
            if (!hitPlayers.Add(playerHealth)) continue;

            playerHealth.TakeDamage(damage);
        }

        Debug.Log($"Boss gây sát thương AOE lên {hitPlayers.Count} người chơi.");
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRadius);
    }
}