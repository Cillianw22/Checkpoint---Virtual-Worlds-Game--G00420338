using UnityEngine;

public class TutorialDirector : MonoBehaviour
{
    [Header("References")]
    public Transform player;
    public TutorialTextUI tutorialUI;

    [Header("Pacing")]
    public float minStepTime = 2.0f;

    [Header("Step 1 - Movement")]
    public float moveDistanceToComplete = 0.75f;

    private Vector3 _startPos;
    private int _step = 0;
    private float _stepStartTime = 0f;

    private void Start()
    {
        if (tutorialUI == null) tutorialUI = FindFirstObjectByType<TutorialTextUI>();
        if (player == null)
        {
            var pc = FindFirstObjectByType<PlayerController>();
            if (pc != null) player = pc.transform;
        }

        TutorialGate.ResetAll();
        TutorialGate.enteredDeskZone = false;

        _startPos = player != null ? player.position : Vector3.zero;

        TutorialGate.allowQuestioning = false;
        TutorialGate.allowDecision = false;

        SetStep(1, "TUTORIAL (1/5)\nUse WASD to move. Move a little to continue.");
    }

    private void Update()
    {
        if (!TutorialGate.enabled) return;
        if (tutorialUI == null || player == null) return;

        if (Time.time - _stepStartTime < minStepTime) return;

        if (_step == 1)
        {
            if (Vector3.Distance(player.position, _startPos) >= moveDistanceToComplete)
            {
                TutorialGate.moved = true;
                SetStep(2, "TUTORIAL (2/5)\nGo to the desk area.");
            }
        }
        else if (_step == 2)
        {
            if (TutorialGate.enteredDeskZone)
            {
                SetStep(3,
                    "TUTORIAL (3/5)\n" +
                    "Press E to enter the PC.\n" +
                    "Press E again to exit the PC."
                );
            }
        }
        else if (_step == 3)
        {
            if (TutorialGate.pcEntered && TutorialGate.pcExited)
            {
                TutorialGate.allowQuestioning = true;
                SetStep(4,
                    "TUTORIAL (4/5)\n" +
                    "Approach the visitor and press 1–5 to ask ONE question."
                );
            }
        }
        else if (_step == 4)
        {
            if (TutorialGate.questionAsked)
            {
                TutorialGate.allowQuestioning = false;
                TutorialGate.allowDecision = true;
                SetStep(5, "TUTORIAL (5/5)\nNow decide: Allow or Deny.");
            }
        }
        else if (_step == 5)
        {
            if (TutorialGate.decisionMade)
            {
                TutorialGate.allowDecision = true;
                TutorialGate.allowQuestioning = true;
                TutorialGate.enabled = false;

                tutorialUI.Clear();
                tutorialUI.Show("Tutorial complete!\nContinue playing or return to the main game.");

                _step = 999;
            }
        }
    }

    private void SetStep(int newStep, string message)
    {
        _step = newStep;
        _stepStartTime = Time.time;

        tutorialUI.Clear();
        tutorialUI.Show(message);
    }
}
