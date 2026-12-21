using UnityEngine;

public class BookPickup : MonoBehaviour
{
    [SerializeField] private float emotionAmount = 10f;

    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerEmotion playerEmotion = other.GetComponentInParent<PlayerEmotion>();
        if (playerEmotion == null) return;

        playerEmotion.AddEmotion(emotionAmount);
        Destroy(gameObject);
    }
}