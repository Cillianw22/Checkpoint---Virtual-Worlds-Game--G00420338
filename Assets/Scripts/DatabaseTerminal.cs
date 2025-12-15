using UnityEngine;
using TMPro;

public class DatabaseTerminal : MonoBehaviour
{
    [Header("UI References")]
    public Canvas screenCanvas;               // the world-space canvas on the PC
    public TMP_InputField nameInputField;
    public TextMeshProUGUI resultText;

    [Header("Interaction")]
    public string useKeyText = "Press E to use database";

    private bool _playerInRange = false;
    private bool _usingTerminal = false;

    private void Start()
    {
        if (screenCanvas != null)
            screenCanvas.enabled = false; // start off

        // Don't touch cursor here; Game/other systems handle it
    }

    private void Update()
    {
        // Open / close with E while in range
        if (_playerInRange && Input.GetKeyDown(KeyCode.E))
        {
            ToggleTerminal();
        }

        // Always allow Escape to close
        if (_usingTerminal && Input.GetKeyDown(KeyCode.Escape))
        {
            ToggleTerminal();
        }
    }

    private void ToggleTerminal()
    {
        _usingTerminal = !_usingTerminal;

        if (screenCanvas != null)
            screenCanvas.enabled = _usingTerminal;

        SetCursorVisible(_usingTerminal);

        if (_usingTerminal)
        {
            // Optional: pre-fill with current visitor name
            PersonData current = GameManager.Instance?.GetCurrentVisitorData();
            if (current != null && nameInputField != null)
            {
                nameInputField.text = current.personName;
            }

            if (resultText != null)
                resultText.text = "No Record Loaded.";
        }
    }

    private void SetCursorVisible(bool visible)
    {
        Cursor.visible = visible;
        Cursor.lockState = visible ? CursorLockMode.None : CursorLockMode.Locked;
    }

    private void OnTriggerEnter(Collider other)
    {
        // Make sure this type matches your player script name
        if (other.GetComponentInParent<PlayerController>() != null)
        {
            _playerInRange = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.GetComponentInParent<PlayerController>() != null)
        {
            _playerInRange = false;

            // Auto-close if player walks away while using it
            if (_usingTerminal)
            {
                _usingTerminal = false;
                if (screenCanvas != null)
                    screenCanvas.enabled = false;
                SetCursorVisible(false);
            }
        }
    }

    // Called by the SEARCH button
    public void OnSearchButtonPressed()
    {
        if (nameInputField == null || resultText == null)
            return;

        string query = nameInputField.text.Trim();
        if (string.IsNullOrEmpty(query))
        {
            resultText.text = "Enter a name to search.";
            return;
        }

        PersonData found = GameManager.Instance.FindPersonByName(query);
        if (found == null)
        {
            resultText.text = $"No records found for \"{query}\".";
        }
        else
        {
            resultText.text =
                $"NAME: {found.personName}\n" +
                $"BLOOD TYPE: {found.bloodType}\n" +
                $"OCCUPATION: {found.occupation}\n";
        }
    }
}
