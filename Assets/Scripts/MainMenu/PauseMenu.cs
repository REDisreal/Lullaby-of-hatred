using UnityEngine;
using UnityEngine.InputSystem;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject confirmPanel;
    [SerializeField] private PlayerHealth playerHealth;
    private bool isPaused;

    private void Start()
    {
        pausePanel.SetActive(false);
        confirmPanel.SetActive(false);
        isPaused = false;
        Time.timeScale = 1f;
    }
    private void Update()
    {
        if (playerHealth == null) return;

        if (UpgradeMenu.IsOpen) return;

        Keyboard keyboard = Keyboard.current;
        if (keyboard == null || !keyboard.escapeKey.wasPressedThisFrame) return;

        if (confirmPanel.activeSelf)
        {
            HideSurrenderConfirm();
        }
        else if (isPaused)
        {
            Resume();
        }
        else
        {
            Pause();
        }
    }

    public void Pause()
    {
        pausePanel.SetActive(true);
        confirmPanel.SetActive(false);
        isPaused = true;
        Time.timeScale = 0f;
    }

    public void Resume()
    {
        pausePanel.SetActive(false);
        confirmPanel.SetActive(false);
        isPaused = false;
        Time.timeScale = 1f;
    }

    public void ShowSurrenderConfirm()
    {
        pausePanel.SetActive(false);
        confirmPanel.SetActive(true);
    }

    public void HideSurrenderConfirm()
    {
        pausePanel.SetActive(true);
        confirmPanel.SetActive(false);
    }

    public void Surrender()
    {
        Resume();

        if (playerHealth != null)
        {
            playerHealth.Die();
        }
    }
}