using UnityEngine;

[System.Serializable]
public class CharacterSprites
{
    public string characterName;
    public Sprite idleSprite;
    public Sprite moveSprite;
}

[RequireComponent(typeof(PlayerMovement))]
public class CharacterApplier : MonoBehaviour
{
    [Tooltip("Thứ tự trong danh sách phải khớp với nút ở màn chọn nhân vật (nút đầu tiên = phần tử 0)")]
    [SerializeField] private CharacterSprites[] characters;

    private void Awake()
    {
        if (characters.Length == 0) return;

        int index = GameSession.SelectedCharacterIndex;

        if (index < 0 || index >= characters.Length)
        {
            index = 0;
        }

        CharacterSprites chosen = characters[index];
        GetComponent<PlayerMovement>().SetSprites(chosen.idleSprite, chosen.moveSprite);
    }
}