
using UnityEngine;

public class BookPickup : MonoBehaviour
{
    [Header("Book Type")]
    [SerializeField] private bool isGoldBook;

    [Header("Emotion")]
    [SerializeField] private float emotionAmount = 10f;

    [Header("Magnet")]
    [SerializeField] private float magnetSpeed = 8f;

    [Header("Gold Book Upgrade")]
    [SerializeField] private UpgradeMenu upgradeMenu;

    private Transform magnetTarget;
    private bool collected;

    private void Awake()
    {
        if (upgradeMenu == null)
        {
            upgradeMenu = FindAnyObjectByType<UpgradeMenu>();
        }
    }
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
        if (collected) return;

        PlayerEmotion playerEmotion =
            other.GetComponentInParent<PlayerEmotion>();

        if (playerEmotion == null) return;

        collected = true;

        if (isGoldBook)
        {
            if (upgradeMenu != null)
            {
                upgradeMenu.OnGoldBookCollected();
            }
            else
            {
                Debug.LogWarning("Gold Book chưa được gán UpgradeMenu!");
            }

            Destroy(gameObject);
            return;
        }

        PlayerPassiveSkills passives =
            other.GetComponentInParent<PlayerPassiveSkills>();

        float multiplier = passives != null
            ? passives.EmotionMultiplier
            : 1f;

        playerEmotion.AddEmotion(emotionAmount * multiplier);

        Destroy(gameObject);
    }
}
