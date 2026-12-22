
using UnityEngine;

public class BookPickup : MonoBehaviour
{
    [Header("Emotion")]
    [SerializeField] private float emotionAmount = 10f;

    [Header("Magnet")]
    [SerializeField] private float magnetSpeed = 8f;

    private Transform magnetTarget;

    public void SetMagnetTarget(Transform target)
    {
        magnetTarget = target;
    }

    private void Update()
    {
        if (magnetTarget == null) return;

        transform.position = Vector2.MoveTowards(
            transform.position,
            magnetTarget.position,
            magnetSpeed * Time.deltaTime
        );
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerEmotion playerEmotion =
            other.GetComponentInParent<PlayerEmotion>();

        if (playerEmotion == null) return;

        PlayerPassiveSkills passives =
            other.GetComponentInParent<PlayerPassiveSkills>();

        float multiplier = passives != null
            ? passives.EmotionMultiplier
            : 1f;

        playerEmotion.AddEmotion(emotionAmount * multiplier);

        Destroy(gameObject);
    }
}
