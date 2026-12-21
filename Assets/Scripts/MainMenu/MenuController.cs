using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuController : MonoBehaviour
{
    [SerializeField] private GameObject[] panels;

    private void Start()
    {
        if (panels.Length > 0)
        {
            ShowPanel(panels[0]);
        }
    }

    public void ShowPanel(GameObject panelToShow)
    {
        foreach (GameObject panel in panels)
        {
            panel.SetActive(panel == panelToShow);
        }
    }
    public void SelectLevel(string sceneName)
    {
        GameSession.SelectedLevelScene = sceneName;
    }
    public void PlayWithCharacter(int characterIndex)
    {
        GameSession.SelectedCharacterIndex = characterIndex;
        SceneManager.LoadScene(GameSession.SelectedLevelScene);
    }
}