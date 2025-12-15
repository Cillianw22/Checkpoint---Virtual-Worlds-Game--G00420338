using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameOverUI : MonoBehaviour
{
    public GameObject panel;
    public TextMeshProUGUI statsText;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip gameOverClip;
    public bool playOnce = true;

    private bool _played;

    private void Awake()
    {
        if (panel != null)
            panel.SetActive(false);

        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();
    }

    public void ShowGameOver(int total, int right)
    {
        int wrong = total - right;

        if (panel != null)
            panel.SetActive(true);

        if (statsText != null)
        {
            statsText.text =
                "GAME OVER\n\n" +
                $"Visitors processed: {total}\n" +
                $"Right: {right}\n" +
                $"Wrong: {wrong}";
        }

        // 🔊 Play sound
        if (audioSource != null && gameOverClip != null)
        {
            if (!playOnce || !_played)
            {
                audioSource.PlayOneShot(gameOverClip);
                _played = true;
            }
        }

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        PlayerController.inputEnabled = false;

        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;

        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;

        PlayerController.inputEnabled = true;

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

public void QuitGame()
{
    // Unpause the game
    Time.timeScale = 1f;

    // Restore cursor for UI
    Cursor.visible = true;
    Cursor.lockState = CursorLockMode.None;

    // Disable player input safely
    PlayerController.inputEnabled = false;

    // Load main menu scene
    SceneManager.LoadScene("MainMenu");
}

}
