using UnityEngine;

public class VisitorConversation : MonoBehaviour
{
    private Visitor _visitor;
    private bool _playerInRange;

    private void Awake()
    {
        _visitor = GetComponent<Visitor>();
        if (_visitor == null)
        {
            Debug.LogWarning("VisitorConversation: No Visitor component found on this GameObject.");
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        // Use your actual player movement script name here if not PlayerController
        var pc = other.GetComponentInParent<PlayerController>();
        if (pc != null)
        {
            _playerInRange = true;

            if (GameManager.Instance != null && GameManager.Instance.uiManager != null)
            {
                GameManager.Instance.uiManager.ShowDialogue(
                    "Press 1: Ask name  |  2: Ask occupation  |  3: Ask blood type"
                );
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        var pc = other.GetComponentInParent<PlayerController>();
        if (pc != null)
        {
            _playerInRange = false;

            if (GameManager.Instance != null && GameManager.Instance.uiManager != null)
            {
                GameManager.Instance.uiManager.ClearDialogue();
            }
        }
    }

    private void Update()
    {
        if (!_playerInRange || _visitor == null) return;

        PersonData data = _visitor.trueIdentity;
        if (data == null) return;

        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            GameManager.Instance.uiManager.ShowDialogue(
                $"Visitor: My name is {data.personName}."
            );
        }
        else if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            GameManager.Instance.uiManager.ShowDialogue(
                $"Visitor: I work as a {data.occupation}."
            );
        }
        else if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            GameManager.Instance.uiManager.ShowDialogue(
                $"Visitor: My blood type is {data.bloodType}."
            );
        }
    }
}
