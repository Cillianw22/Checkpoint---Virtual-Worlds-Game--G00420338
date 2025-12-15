using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    [Header("Card UI")]
    public GameObject idPanelRoot;
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI bloodText;
    public TextMeshProUGUI occupationText;
    public TextMeshProUGUI originText;
    public TextMeshProUGUI purposeText;
    public Image portraitImage;

    [Header("Feedback")]
    public TextMeshProUGUI resultText;
    public TextMeshProUGUI scoreText;

    [Header("Final Screen")]
    public GameObject finalPanel;
    public TextMeshProUGUI finalScoreText;

    [Header("Dialogue")]
    public TextMeshProUGUI dialogueText;

    private void Start()
    {
        if (idPanelRoot != null)
            idPanelRoot.SetActive(false);

        if (resultText != null)
            resultText.text = "";

        UpdateScore(0, 0, 0);

        if (finalPanel != null)
            finalPanel.SetActive(false);

        ClearDialogue();
    }

    public void HideCardPanel()
    {
        if (idPanelRoot != null)
            idPanelRoot.SetActive(false);
    }

    public void ShowCard(PersonData data)
    {
        if (idPanelRoot != null)
            idPanelRoot.SetActive(true);

        if (nameText != null) nameText.text = $"Name: {data.personName}";
        if (bloodText != null) bloodText.text = $"Blood Type: {data.bloodType}";
        if (occupationText != null) occupationText.text = $"Occupation: {data.occupation}";
        if (originText != null) originText.text = $"Origin: {data.origin}";
        if (purposeText != null) purposeText.text = $"Purpose: {data.purpose}";
        if (portraitImage != null) portraitImage.sprite = data.portrait;

        if (resultText != null)
            resultText.text = "";
    }

    public void ShowResultText(string msg, bool success)
    {
        if (resultText != null)
            resultText.text = msg;
    }

    public void UpdateScore(int score, int processed, int maxVisitors)
    {
        if (scoreText == null) return;

        int wrong = Mathf.Max(0, processed - score);

        if (maxVisitors > 0)
        {
            scoreText.text =
                $"Visitors: {processed}/{maxVisitors}\n" +
                $"Right: {score}   Wrong: {wrong}";
        }
        else
        {
            scoreText.text = $"Right: {score}   Wrong: {wrong}";
        }
    }

    public void ShowFinalScreen(int score, int maxVisitors, bool passed)
    {
        if (finalPanel == null) return;

        finalPanel.SetActive(true);

        if (finalScoreText == null) return;

        int wrong = Mathf.Max(0, maxVisitors - score);

        finalScoreText.text =
            $"GAME OVER\n\n" +
            $"Visitors processed: {maxVisitors}\n" +
            $"Right: {score}\n" +
            $"Wrong: {wrong}";
    }

    public void OnAllowButton()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.PlayerChoseAllow();
    }

    public void OnDenyButton()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.PlayerChoseDeny();
    }

    public void OnCloseButton()
    {
        HideCardPanel();

        var pc = FindFirstObjectByType<MainPCInteraction>();
        if (pc != null)
            pc.ExitPC();
    }

    public void ShowDialogue(string msg)
    {
        if (dialogueText == null) return;
        dialogueText.text = msg;
    }

    public void ClearDialogue()
    {
        if (dialogueText == null) return;
        dialogueText.text = "";
    }

    public void OnRestartButton()
    {
        var scene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(scene.buildIndex);
    }
}
