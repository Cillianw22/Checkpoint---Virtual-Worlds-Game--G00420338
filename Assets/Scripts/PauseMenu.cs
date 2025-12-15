using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    public GameObject pauseMenu;

    public static bool isPaused = false;

    [Header("Audio")]
    public bool isMuted = false;

    [Header("Scenes")]
    public string mainMenuSceneName = "MainMenu";

    private void Start()
    {
        if (pauseMenu != null)
            pauseMenu.SetActive(false);

        // Start unpaused
        Time.timeScale = 1f;
        isPaused = false;

        // Start in gameplay mode: cursor hidden + locked
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;

        // Apply mute state at start
        AudioListener.pause = isMuted;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
                ResumeGame();
            else
                PauseGame();
        }
    }

    public void PauseGame()
    {
        if (pauseMenu != null)
            pauseMenu.SetActive(true);

        Time.timeScale = 0f;
        isPaused = true;

        // Stop player input
        PlayerController.inputEnabled = false;

        // Show cursor for UI
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    public void ResumeGame()
    {
        if (pauseMenu != null)
            pauseMenu.SetActive(false);

        Time.timeScale = 1f;
        isPaused = false;

        // Re-enable player input
        PlayerController.inputEnabled = true;

        // Hide/lock cursor back for gameplay
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    // 🔇 MUTE ALL AUDIO BUTTON
    public void ToggleMute()
    {
        isMuted = !isMuted;
        AudioListener.pause = isMuted;
    }

    // 🔄 Restart current scene
    public void OnRestartButton()
    {
        Time.timeScale = 1f;
        isPaused = false;
        PlayerController.inputEnabled = true;

        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;

        var scene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(scene.buildIndex);
    }

    // 🏠 Quit to Main Menu (UPDATED)
    public void OnQuitButton()
    {
        // Fully reset state before leaving
        Time.timeScale = 1f;
        isPaused = false;
        PlayerController.inputEnabled = true;

        // Cursor visible for menu
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        SceneManager.LoadScene(mainMenuSceneName);
    }
}
