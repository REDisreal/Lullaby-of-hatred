using UnityEngine;
using UnityEngine.Events;

public class PlayerEmotion : MonoBehaviour
{
    [SerializeField] private float levelScale = 4f;

    [SerializeField] private float exponent = 2.1f;

    [SerializeField] private UnityEvent onLevelUp;

    private int level = 1;
    private float currentEmotion;
    private float emotionToNextLevel;

    public int Level => level;
    public float CurrentEmotion => currentEmotion;
    public float EmotionToNextLevel => emotionToNextLevel;

    private void Awake()
    {
        emotionToNextLevel = CalculateXpToNextLevel(level);
    }

    public void AddEmotion(float amount)
    {
        currentEmotion += amount;

        while (currentEmotion >= emotionToNextLevel)
        {
            currentEmotion -= emotionToNextLevel;
            level++;
            emotionToNextLevel = CalculateXpToNextLevel(level);

            onLevelUp.Invoke();
        }
    }

    private float CalculateXpToNextLevel(int currentLevel)
    {
        float upper = Mathf.Round(Mathf.Pow(levelScale * (currentLevel + 1), exponent));
        float lower = Mathf.Round(Mathf.Pow(levelScale * currentLevel, exponent));

        return Mathf.Max(upper - lower, 1f);
    }
}