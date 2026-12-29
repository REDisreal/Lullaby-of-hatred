using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
    [SerializeField] private float damage = 10f;
    [SerializeField] private float attackCooldown = 1f;

    private float nextAttackTime;

    public void SetDamageMultiplier(float multiplier)
    {
        damage *= multiplier;
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (Time.time < nextAttackTime) return;

        PlayerHealth playerHealth =
            collision.gameObject.GetComponentInParent<PlayerHealth>();

        if (playerHealth == null) return;
        
        Debug.Log($"Quái gây {damage} damage");
        playerHealth.TakeDamage(damage);
        nextAttackTime = Time.time + attackCooldown;
    }
}