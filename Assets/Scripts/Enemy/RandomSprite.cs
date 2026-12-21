using UnityEngine;

public class RandomSprite : MonoBehaviour
{
    [SerializeField] private Sprite[] sprites;

    private void Awake()
    {
        SpriteRenderer spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        if (spriteRenderer == null || sprites.Length == 0) return;
        int index = Random.Range(0, sprites.Length);
        spriteRenderer.sprite = sprites[index];
    }
}