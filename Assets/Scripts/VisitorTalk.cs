using UnityEngine;

public class VisitorTalk : MonoBehaviour
{
    [Header("Prompt")]
    [TextArea]
    public string prompt =
        "Press 1: Name  |  2: Occupation  |  3: Blood type  |  4: Origin  |  5: Purpose";

    public bool keepPromptVisibleWhileInRange = true;

    private Visitor _visitor;
    private bool _inRange;

    private DialogueUI _uiCached;

    private void Awake()
    {
        _visitor = GetComponentInParent<Visitor>();
        if (_visitor == null)
            Debug.LogError("[VisitorTalk] No Visitor found in parents. Put this on a child of the Visitor prefab.");
    }

    private DialogueUI GetUI()
    {
        if (_uiCached != null) return _uiCached;

        // Prefer singleton if it exists
        if (DialogueUI.Instance != null)
        {
            _uiCached = DialogueUI.Instance;
            return _uiCached;
        }

        // Fallback: find one in the scene (works even if singleton isn't set)
        _uiCached = FindFirstObjectByType<DialogueUI>();

        return _uiCached;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponentInParent<PlayerController>() == null) return;

        _inRange = true;
        ShowPrompt();
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.GetComponentInParent<PlayerController>() == null) return;

        _inRange = false;
        GetUI()?.Clear();
    }

    private void Update()
    {
        if (!_inRange) return;
        if (_visitor == null || _visitor.trueIdentity == null) return;

        var ui = GetUI();
        if (ui == null)
        {
            Debug.LogError("[VisitorTalk] No DialogueUI found in scene. Make sure DialogueUI.cs is on DialogueCanvas in THIS scene.");
            return;
        }

        if (keepPromptVisibleWhileInRange && ui.IsEmpty())
            ui.Show(prompt);

        if (Input.GetKeyDown(KeyCode.Alpha1)) ui.Show("Visitor: My name is " + _visitor.trueIdentity.personName + ".");
        else if (Input.GetKeyDown(KeyCode.Alpha2)) ui.Show("Visitor: I work as a " + _visitor.trueIdentity.occupation + ".");
        else if (Input.GetKeyDown(KeyCode.Alpha3)) ui.Show("Visitor: My blood type is " + _visitor.trueIdentity.bloodType + ".");
        else if (Input.GetKeyDown(KeyCode.Alpha4)) ui.Show("Visitor: I'm coming from " + _visitor.trueIdentity.origin + ".");
        else if (Input.GetKeyDown(KeyCode.Alpha5)) ui.Show("Visitor: I'm here for " + _visitor.trueIdentity.purpose + ".");
    }

    private void ShowPrompt()
    {
        var ui = GetUI();
        if (ui == null)
        {
            Debug.LogError("[VisitorTalk] Cannot show prompt: DialogueUI not found. Put DialogueUI.cs on DialogueCanvas in the active scene.");
            return;
        }

        ui.Show(prompt);
    }
}
