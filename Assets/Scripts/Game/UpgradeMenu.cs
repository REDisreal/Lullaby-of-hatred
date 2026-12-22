using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public enum UpgradeType
{
    Damage,
    AttackSpeed,
    HitboxSize,
    MaxHealth,
    HealthRegen,
    CollectionRange,
    CritChance,
    CritDamage
}

[System.Serializable]
public class UpgradeOption
{
    public string title;
    [TextArea] public string description;
    public UpgradeType type;
    public float amount;
}

public class UpgradeMenu : MonoBehaviour
{
    [Header("Giao diện")]
    [SerializeField] private GameObject upgradePanel;
    [SerializeField] private Button[] slotButtons;

    [Header("Danh sách nâng cấp")]
    [Tooltip("Tất cả nâng cấp có thể xuất hiện. Cần ít nhất bằng số nút lựa chọn")]
    [SerializeField] private UpgradeOption[] allOptions;

    [Header("Đối tượng được nâng cấp")]
    [SerializeField] private PlayerAttack playerAttack;
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private BookMagnet bookMagnet;

    public static bool IsOpen { get; private set; }

    private UpgradeOption[] currentChoices;
    private int pendingLevelUps;

    private void Awake()
    {
        currentChoices = new UpgradeOption[slotButtons.Length];
    }

    private void Start()
    {
        upgradePanel.SetActive(false);
        IsOpen = false;
    }

    private void OnDestroy()
    {
        IsOpen = false;
    }

    public void OnLevelUp()
    {
        pendingLevelUps++;

        if (!IsOpen)
        {
            ShowChoices();
        }
    }

    private void ShowChoices()
    {
        List<int> pool = new List<int>();
        for (int i = 0; i < allOptions.Length; i++)
        {
            pool.Add(i);
        }

        for (int slot = 0; slot < slotButtons.Length; slot++)
        {
            if (pool.Count == 0)
            {
                slotButtons[slot].gameObject.SetActive(false);
                continue;
            }

            int pick = Random.Range(0, pool.Count);
            UpgradeOption option = allOptions[pool[pick]];
            pool.RemoveAt(pick);

            currentChoices[slot] = option;

            slotButtons[slot].gameObject.SetActive(true);
            slotButtons[slot].GetComponentInChildren<TMP_Text>(true).text = option.title + "\n" + option.description;
        }

        upgradePanel.SetActive(true);
        IsOpen = true;
        Time.timeScale = 0f;
    }

    public void ChooseSlot(int slot)
    {
        if (slot < 0 || slot >= currentChoices.Length || currentChoices[slot] == null) return;

        ApplyUpgrade(currentChoices[slot]);
        pendingLevelUps--;

        if (pendingLevelUps > 0)
        {
            ShowChoices();
        }
        else
        {
            upgradePanel.SetActive(false);
            IsOpen = false;
            Time.timeScale = 1f;
        }
    }

    private void ApplyUpgrade(UpgradeOption option)
    {
        switch (option.type)
        {
            case UpgradeType.Damage:
                playerAttack.AddDamage(option.amount);
                break;

            case UpgradeType.AttackSpeed:
                playerAttack.ReduceAttackInterval(option.amount);
                break;

            case UpgradeType.HitboxSize:
                playerAttack.GrowHitbox(option.amount);
                break;

            case UpgradeType.MaxHealth:
                playerHealth.IncreaseMaxHealth(option.amount);
                break;

            case UpgradeType.HealthRegen:
                playerHealth.IncreaseRegen(option.amount);
                break;
            case UpgradeType.CollectionRange:
                bookMagnet.IncreaseMagnetRadius(option.amount);
                break;
            case UpgradeType.CritChance:
                playerAttack.IncreaseCritChance(option.amount);
                break;
            case UpgradeType.CritDamage:
                playerAttack.IncreaseCritMultiplier(option.amount);
                break;
        }
    }
}