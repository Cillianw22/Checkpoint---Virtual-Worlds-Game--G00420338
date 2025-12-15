using TMPro;
using UnityEngine;

public class DialogueUI : MonoBehaviour
{
    public static DialogueUI Instance { get; private set; }

    [Header("UI")]
    public TextMeshProUGUI dialogueText;

    [Header("Optional")]
    public bool clearOnDisable = true;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void OnDisable()
    {
        if (clearOnDisable) Clear();
    }

    public void Show(string message)
    {
        if (dialogueText == null)
        {
            Debug.LogError("[DialogueUI] dialogueText is not assigned on DialogueUI.");
            return;
        }

        dialogueText.gameObject.SetActive(true);
        dialogueText.text = message;
    }

    public void Clear()
    {
        if (dialogueText == null) return;
        dialogueText.text = "";
    }

    public bool IsEmpty()
    {
        if (dialogueText == null) return true;
        return string.IsNullOrWhiteSpace(dialogueText.text);
    }
}
