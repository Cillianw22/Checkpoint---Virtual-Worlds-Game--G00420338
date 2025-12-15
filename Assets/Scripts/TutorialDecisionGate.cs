using UnityEngine;

public class TutorialDecisionGate : MonoBehaviour
{
    public void Allow()
    {
        if (TutorialGate.enabled && !TutorialGate.allowDecision)
            return;

        TutorialGate.decisionMade = true;
        GameManager.Instance.PlayerChoseAllow();
    }

    public void Deny()
    {
        if (TutorialGate.enabled && !TutorialGate.allowDecision)
            return;

        TutorialGate.decisionMade = true;
        GameManager.Instance.PlayerChoseDeny();
    }
}
