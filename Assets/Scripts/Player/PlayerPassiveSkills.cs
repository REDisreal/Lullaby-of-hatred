
using UnityEngine;

public class PlayerPassiveSkills : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerAttack playerAttack;
    [SerializeField] private SorrowGhost sorrowGhost;
    [SerializeField] private MaskPassive maskPassive;

    [Header("Glove")]
    [SerializeField] private float gloveDamagePerLevel = 2f;

    [Header("Sorrow")]
    [SerializeField] private float emotionBonusPerLevel = 0.1f;

    private const int MaxLevel = 3;

    private int gloveLevel;
    private int sorrowLevel;
    private int maskLevel;

    public int GloveLevel => gloveLevel;
    public int SorrowLevel => sorrowLevel;
    public int MaskLevel => maskLevel;

    public float EmotionMultiplier =>
        1f + sorrowLevel * emotionBonusPerLevel;

    private void Awake()
    {
        if (maskPassive == null)
            maskPassive = GetComponent<MaskPassive>();
        if (playerAttack == null)
            playerAttack = GetComponent<PlayerAttack>();

        if (sorrowGhost == null)
            sorrowGhost = GetComponent<SorrowGhost>();
    }

    public bool CanUpgrade(UpgradeType type)
    {
        switch (type)
        {
            case UpgradeType.Glove:
                return gloveLevel < MaxLevel;

            case UpgradeType.Sorrow:
                return sorrowLevel < MaxLevel;

            case UpgradeType.Mask:
                return maskLevel < MaxLevel;

            default:
                return true;
        }
    }

    public void UpgradeGlove()
    {
        if (gloveLevel >= MaxLevel) return;

        gloveLevel++;

        if (playerAttack != null)
            playerAttack.AddDamage(gloveDamagePerLevel);

        Debug.Log("Glove Level: " + gloveLevel);
    }

    public void UpgradeSorrow()
    {
        if (sorrowLevel >= MaxLevel) return;

        sorrowLevel++;

        if (sorrowGhost != null)
            sorrowGhost.SetLevel(sorrowLevel);

        Debug.Log("Sorrow Level: " + sorrowLevel);
    }
    public void UpgradeMask()
    {
        if (maskLevel >= MaxLevel) return;

        maskLevel++;

        if (maskPassive != null)
            maskPassive.SetLevel(maskLevel);

        Debug.Log("Mask Level: " + maskLevel);
    }
}
