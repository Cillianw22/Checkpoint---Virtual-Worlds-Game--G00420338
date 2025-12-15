using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuUI : MonoBehaviour
{
    [Header("Scene Names")]
    public string mainGameScene = "MainScene";
    public string tutorialScene = "TutorialScene";

    public void PlayGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(mainGameScene);
    }

    public void PlayTutorial()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(tutorialScene);
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
