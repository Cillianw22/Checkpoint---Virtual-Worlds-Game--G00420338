public static class TutorialGate
{
    public static bool enabled = false;

    public static bool allowMovement = true;
    public static bool allowQuestioning = false;
    public static bool allowDecision = false;

    public static bool moved = false;
    public static bool enteredDeskZone = false;
    public static bool questionAsked = false;
    public static bool decisionMade = false;

    public static bool pcEntered;
    public static bool pcExited;

    public static void ResetAll()
    {
        enabled = true;
        moved = false;
        enteredDeskZone = false;
        questionAsked = false;
        decisionMade = false;

        pcEntered = false;
        pcExited = false;

        allowQuestioning = false;
        allowDecision = false;
    }

}
