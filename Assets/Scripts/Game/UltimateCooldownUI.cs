
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UltimateCooldownUI : MonoBehaviour
{
    [SerializeField] private PlayerUltimate ultimate;
    [SerializeField] private TMP_Text cooldownText;
    [SerializeField] private Image cooldownOverlay;

    private void Update()
    {
        if (ultimate == null) return;

        float remaining = ultimate.CooldownRemaining;

        if (remaining > 0f)
        {
            cooldownText.text = Mathf.CeilToInt(remaining).ToString();
            cooldownText.gameObject.SetActive(true);

            if (cooldownOverlay != null)
            {
                cooldownOverlay.fillAmount =
                    remaining / ultimate.CooldownDuration;
            }
        }
        else
        {
            cooldownText.gameObject.SetActive(false);

            if (cooldownOverlay != null)
            {
                cooldownOverlay.fillAmount = 0f;
            }
        }
    }
}
