using UnityEngine;
using UnityEngine.UI;


public class EmotionBar : MonoBehaviour
{
    [SerializeField] private PlayerEmotion playerEmotion;
    [SerializeField] private Image fillImage;

    private void Update()
    {
        if (playerEmotion == null) return;

        fillImage.fillAmount = playerEmotion.CurrentEmotion / playerEmotion.EmotionToNextLevel;
    }
}