using UnityEngine;

public class PlayerEmotion : MonoBehaviour
{
    [SerializeField] private float maxEmotion = 100f;

    private float currentEmotion;
    public float CurrentEmotion => currentEmotion;
    public float MaxEmotion => maxEmotion;

    public void AddEmotion(float amount)
    {
        currentEmotion = Mathf.Min(currentEmotion + amount, maxEmotion);
        if (currentEmotion == maxEmotion)
        {
            LevelUp();
            currentEmotion = 0f;
        }
    }
    public void LevelUp()
    {
        Debug.Log("Lên cấp");
    }
}