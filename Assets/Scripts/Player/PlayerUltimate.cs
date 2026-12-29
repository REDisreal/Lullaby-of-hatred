using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerUltimate : MonoBehaviour
{
    [Header("Ultimate Settings")]
    [SerializeField] private float ultimateDamage = 200f;
    [SerializeField] private float aoeRadius = 5f;
    [SerializeField] private float cooldown = 15f;
    [SerializeField] private LayerMask enemyLayer;

    private float cooldownTimer = 0f;
    private bool isReady = true;

    private void Update()
    {
        if (UpgradeMenu.IsOpen) return;

        if (!isReady)
        {
            cooldownTimer -= Time.deltaTime;

            if (cooldownTimer <= 0f)
            {
                cooldownTimer = 0f;
                isReady = true;
                Debug.Log("Ultimate đã sẵn sàng!");
            }
        }

        if (Mouse.current != null &&
            Mouse.current.rightButton.wasPressedThisFrame)
        {
            ActivateUltimate();
        }
    }

    public void ActivateUltimate()
    {
        if (!isReady) return;
        if (UpgradeMenu.IsOpen) return;

        isReady = false;
        cooldownTimer = cooldown;

        Collider2D[] hits = Physics2D.OverlapCircleAll(
            transform.position,
            aoeRadius,
            enemyLayer
        );

        HashSet<EnemyHealth> hitEnemies = new HashSet<EnemyHealth>();

        foreach (Collider2D hit in hits)
        {
            EnemyHealth enemy = hit.GetComponentInParent<EnemyHealth>();

            if (enemy == null) continue;
            if (!hitEnemies.Add(enemy)) continue;

            // Use the player-damage route so Sorrow Mark affects Ultimate too.
            enemy.TakePlayerDamage(ultimateDamage);
        }

        Debug.Log("Ultimate gây " + ultimateDamage +
                  " damage lên " + hitEnemies.Count + " kẻ địch!");
    }

    public bool IsReady => isReady;
    public float CooldownRemaining => Mathf.Max(cooldownTimer, 0f);
    public float CooldownDuration => cooldown;

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.magenta;
        Gizmos.DrawWireSphere(transform.position, aoeRadius);
    }
}