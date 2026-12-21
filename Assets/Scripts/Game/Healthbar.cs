using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HealthBar : MonoBehaviour
{
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private Image fillImage;
    [SerializeField] private TextMeshProUGUI hpText;

    private void Update()
    {
        if (playerHealth == null)
        {
            fillImage.fillAmount = 0f;
            hpText.text = "0 / 0 HP";
            return;
        }
        float currentHP = playerHealth.CurrentHealth;
        float maxHP = playerHealth.MaxHealth;
        fillImage.fillAmount = currentHP / maxHP;
        hpText.text = "HP: " + Mathf.FloorToInt(currentHP)+ " / "+ Mathf.CeilToInt(maxHP);
    }
}