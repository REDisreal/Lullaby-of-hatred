using UnityEngine;

public class VictoryManager : MonoBehaviour
{
    [SerializeField] private GameObject victoryPanel;
    [SerializeField] private GameTimer gameTimer;
    [SerializeField] private Spawner spawner;

    private bool isVictory;

    private void Start()
    {
        if (victoryPanel != null)
            victoryPanel.SetActive(false);
    }

    public void WinGame()
    {
        if (isVictory) return;

        isVictory = true;

        if (gameTimer != null)
            gameTimer.StopTimer();

        if (spawner != null)
            spawner.enabled = false;

        if (victoryPanel != null)
            victoryPanel.SetActive(true);

        Time.timeScale = 0f;
    }
}