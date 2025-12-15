using UnityEngine;
using UnityEngine.SceneManagement;

public class VisitorRunTracker : MonoBehaviour
{
    public static VisitorRunTracker Instance { get; private set; }

    [Header("Run Settings")]
    [Tooltip("Game ends when this many visitors have been judged (approved/denied).")]
    public int maxVisitors = 6;

    [Header("Run Stats (read-only)")]
    [SerializeField] private int visitorsJudged = 0;
    [SerializeField] private int guessedRight = 0;
    [SerializeField] private int guessedWrong = 0;

    public bool IsGameOver { get; private set; } = false;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    /// <summary>
    /// Call this exactly once per visitor, at the moment the player finalizes their judgement.
    /// </summary>
    public void RegisterVisitorJudgement(bool wasCorrect)
    {
        if (IsGameOver) return;

        visitorsJudged++;

        if (wasCorrect) guessedRight++;
        else guessedWrong++;

        // Trigger game over once we hit the limit
        if (visitorsJudged >= maxVisitors)
        {
            TriggerGameOver();
        }
    }

    private void TriggerGameOver()
    {
        IsGameOver = true;

        // Freeze gameplay (simple option)
        Time.timeScale = 0f;

        // Show results in your existing dialogue UI (works immediately)
        if (GameManager.Instance != null && GameManager.Instance.uiManager != null)
        {
            GameManager.Instance.uiManager.ShowDialogue(
                $"GAME OVER\n" +
                $"Visitors judged: {visitorsJudged}/{maxVisitors}\n" +
                $"Right: {guessedRight}\n" +
                $"Wrong: {guessedWrong}\n\n" +
                $"Press R to Restart"
            );
        }
    }

    private void Update()
    {
        if (!IsGameOver) return;

        if (Input.GetKeyDown(KeyCode.R))
        {
            RestartRun();
        }
    }

    public void RestartRun()
    {
        Time.timeScale = 1f;

        visitorsJudged = 0;
        guessedRight = 0;
        guessedWrong = 0;
        IsGameOver = false;

        // Reload current scene
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
