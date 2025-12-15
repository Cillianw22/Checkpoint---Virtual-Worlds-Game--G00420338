using UnityEngine;

public class TutorialZoneTrigger : MonoBehaviour
{
private void OnTriggerEnter(Collider other)
{
    if (!TutorialGate.enabled) return;
    if (other.GetComponentInParent<PlayerController>() == null) return;

    TutorialGate.enteredDeskZone = true;
}

}
