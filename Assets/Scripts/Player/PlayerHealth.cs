using UnityEngine;
using UnityEngine.Events;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private float regenPerSecond = 1f;
    [SerializeField] private UnityEvent onDeath;
    [SerializeField] private MaskPassive maskPassive;

    private float currentHealth;
    public float CurrentHealth => currentHealth;
    public float MaxHealth => maxHealth;

    private void Awake()
    {
        currentHealth = maxHealth;
        maskPassive = GetComponent<MaskPassive>();
    }
    private void Update()
    {
        Heal(regenPerSecond * Time.deltaTime);
    }

    public void TakeDamage(float amount)
    {
        if (maskPassive != null && maskPassive.TryBlockDamage())
        {
            Debug.Log("Mask đã chặn sát thương!");
            return;
        }

        currentHealth -= amount;

        Debug.Log("Player nhận " + amount +
            " sát thương, còn " + Mathf.FloorToInt(currentHealth) + " máu");

        if (currentHealth <= 0f)
        {
            Die();
        }
}
    public float Heal(float amount)
    {
        float before = currentHealth;
        currentHealth = Mathf.Min(currentHealth + amount, maxHealth);
        return currentHealth - before;
    }
    public void IncreaseMaxHealth(float amount)
    {
        maxHealth += amount;
        currentHealth += amount;
    }
    public void IncreaseRegen(float amount)
    {
        regenPerSecond += amount;
    }

    public void Die()
    {
        Debug.Log("Player đã chết");
        onDeath.Invoke();
        Destroy(gameObject);
    }
}