using UnityEngine;
using System.Collections;

public class VisitorQuestioning : MonoBehaviour
{
    private Visitor visitor;
    private bool playerInRange;

    [Header("Prompt")]
    [TextArea] public string prompt =
        "Press 1: Name  |  2: Occupation  |  3: Blood type  |  4: Origin  |  5: Purpose";

    [Header("Quality of life")]
    public bool keepPromptVisible = true;
    public float questionCooldown = 0.25f;

    [Header("Typing Effect")]
    public bool useTypewriter = true;
    public float typeSpeed = 0.02f;

    [Header("Lie Tells")]
    [Tooltip("If true, impostors sometimes hesitate when answering lies.")]
    public bool addLieHesitation = true;

    // Lie pattern flags
    private bool lieSetup;
    private bool lieName, lieJob, lieBlood, lieOrigin, liePurpose;

    private float _cooldownUntil = 0f;
    private Coroutine _typingRoutine;

    private UIManager UI => GameManager.Instance != null ? GameManager.Instance.uiManager : null;

    private void Awake()
    {
        visitor = GetComponentInParent<Visitor>();
        if (visitor == null)
            Debug.LogError("[VisitorQuestioning] Visitor not found on this object or parent.");
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponentInParent<PlayerController>() == null) return;

        playerInRange = true;
        ShowPrompt();
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.GetComponentInParent<PlayerController>() == null) return;

        playerInRange = false;
        StopTyping();
        UI?.ClearDialogue();
    }

    private void Update()
    {
        if (!playerInRange) return;
        if (visitor == null || visitor.trueIdentity == null) return;

        // ✅ Tutorial hard-lock: questioning disabled until tutorial allows it
        if (TutorialGate.enabled && !TutorialGate.allowQuestioning)
            return;

        // keep prompt alive if something cleared it
        if (keepPromptVisible && UI != null && UI.dialogueText != null)
        {
            if (string.IsNullOrWhiteSpace(UI.dialogueText.text))
                ShowPrompt();
        }

        // cooldown
        if (Time.time < _cooldownUntil) return;

        if (IsImpostor() && !lieSetup)
            SetupLies();

        // Ask questions + notify tutorial
        if (Input.GetKeyDown(KeyCode.Alpha1)) { AskName(); MarkQuestionAsked(); }
        else if (Input.GetKeyDown(KeyCode.Alpha2)) { AskOccupation(); MarkQuestionAsked(); }
        else if (Input.GetKeyDown(KeyCode.Alpha3)) { AskBlood(); MarkQuestionAsked(); }
        else if (Input.GetKeyDown(KeyCode.Alpha4)) { AskOrigin(); MarkQuestionAsked(); }
        else if (Input.GetKeyDown(KeyCode.Alpha5)) { AskPurpose(); MarkQuestionAsked(); }
    }

    private void MarkQuestionAsked()
    {
        if (TutorialGate.enabled)
            TutorialGate.questionAsked = true;
    }

    private void ShowPrompt()
    {
        SayImmediate(prompt);
    }

    // ---------------- IMPOSTOR / LIE LOGIC ----------------

    private bool IsImpostor() => !visitor.cardIsCorrect;

    private void SetupLies()
    {
        lieSetup = true;

        int lieCount = Random.Range(1, 4); // 1..3 lies
        int[] fields = { 0, 1, 2, 3, 4 };

        // shuffle
        for (int i = 0; i < fields.Length; i++)
        {
            int j = Random.Range(i, fields.Length);
            (fields[i], fields[j]) = (fields[j], fields[i]);
        }

        for (int i = 0; i < lieCount; i++)
        {
            switch (fields[i])
            {
                case 0: lieName = true; break;
                case 1: lieJob = true; break;
                case 2: lieBlood = true; break;
                case 3: lieOrigin = true; break;
                case 4: liePurpose = true; break;
            }
        }
    }

    private PersonData GetAnswerData(bool lieField, out bool isLie)
    {
        if (!IsImpostor())
        {
            isLie = false;
            return visitor.trueIdentity;
        }

        if (lieField && visitor.cardIdentity != null)
        {
            isLie = true;
            return visitor.cardIdentity;
        }

        isLie = false;
        return visitor.trueIdentity;
    }

    // ---------------- QUESTION HANDLERS ----------------

    private void AskName()
    {
        var d = GetAnswerData(lieName, out bool lie);
        SayAsVisitor(BuildLine(lie, $"My name is {d.personName}.", d.personName + "."));
    }

    private void AskOccupation()
    {
        var d = GetAnswerData(lieJob, out bool lie);
        SayAsVisitor(BuildLine(lie, $"I work as a {d.occupation}.", $"{d.occupation}."));
    }

    private void AskBlood()
    {
        var d = GetAnswerData(lieBlood, out bool lie);
        SayAsVisitor(BuildLine(lie, $"My blood type is {d.bloodType}.", $"{d.bloodType}."));
    }

    private void AskOrigin()
    {
        var d = GetAnswerData(lieOrigin, out bool lie);
        string origin = string.IsNullOrWhiteSpace(d.origin) ? "classified" : d.origin;
        SayAsVisitor(BuildLine(lie, $"I'm coming from {origin}.", $"{origin}."));
    }

    private void AskPurpose()
    {
        var d = GetAnswerData(liePurpose, out bool lie);
        string purpose = string.IsNullOrWhiteSpace(d.purpose) ? "work" : d.purpose;
        SayAsVisitor(BuildLine(lie, $"I'm here for {purpose}.", $"{purpose}."));
    }

    // ---------------- PRESENTATION ----------------

    private string BuildLine(bool isLie, string truthful, string shortForm)
    {
        // Simple variation
        string baseLine = Random.value < 0.5f ? truthful : shortForm;

        if (!isLie || !addLieHesitation)
            return baseLine;

        // Add subtle "tells" sometimes
        float r = Random.value;
        if (r < 0.33f) return "Uh… " + baseLine;
        if (r < 0.66f) return "Umm… " + baseLine;
        return baseLine + " (…)";
    }

    private void SayAsVisitor(string line)
    {
        _cooldownUntil = Time.time + questionCooldown;

        if (useTypewriter)
            StartTyping("Visitor: " + line);
        else
            SayImmediate("Visitor: " + line);
    }

    private void SayImmediate(string msg)
    {
        StopTyping();
        UI?.ShowDialogue(msg);
    }

    private void StartTyping(string msg)
    {
        StopTyping();

        if (UI == null || UI.dialogueText == null)
        {
            Debug.LogError("[VisitorQuestioning] UI/dialogueText missing.");
            return;
        }

        _typingRoutine = StartCoroutine(TypeRoutine(msg));
    }

    private void StopTyping()
    {
        if (_typingRoutine != null)
        {
            StopCoroutine(_typingRoutine);
            _typingRoutine = null;
        }
    }

    private IEnumerator TypeRoutine(string msg)
    {
        UI.dialogueText.text = "";

        for (int i = 0; i < msg.Length; i++)
        {
            UI.dialogueText.text += msg[i];
            yield return new WaitForSeconds(typeSpeed);
        }
    }
}
