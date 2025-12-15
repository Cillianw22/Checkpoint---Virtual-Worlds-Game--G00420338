using UnityEngine;

public class MainPCInteraction : MonoBehaviour
{
    [Header("Camera Focus")]
    public Transform cameraFocusPoint;      // point in front of monitor
    public float cameraMoveTime = 0.35f;

    private bool _playerInRange;
    private bool _usingPC;
    private bool _isTransitioning;          // prevents input spam during camera moves

    private Transform _cameraTransform;
    private Vector3 _camOriginalPos;
    private Quaternion _camOriginalRot;
    private Coroutine _camRoutine;

    private void Start()
    {
        if (Camera.main != null)
        {
            _cameraTransform = Camera.main.transform;
            Debug.Log("MainPCInteraction: Found main camera.");
        }
        else
        {
            Debug.LogWarning("MainPCInteraction: No main camera found!");
        }

        if (cameraFocusPoint == null)
        {
            Debug.LogWarning("MainPCInteraction: cameraFocusPoint is NOT assigned!");
        }
    }

    private void Update()
    {
        if (_isTransitioning) return;

        if (_playerInRange && Input.GetKeyDown(KeyCode.E))
        {
            Debug.Log("MainPCInteraction: E pressed while in range. usingPC = " + _usingPC);

            if (!_usingPC)
                EnterPC();
            else
                ExitPC();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        var pc = other.GetComponentInParent<PlayerController>();
        if (pc != null)
        {
            _playerInRange = true;
            Debug.Log("MainPCInteraction: Player entered PC trigger.");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        var pc = other.GetComponentInParent<PlayerController>();
        if (pc != null)
        {
            _playerInRange = false;
            Debug.Log("MainPCInteraction: Player left PC trigger.");

            if (_usingPC)
            {
                ExitPC();
            }
        }
    }

    private void EnterPC()
    {
        if (_cameraTransform == null || cameraFocusPoint == null)
        {
            Debug.LogWarning("MainPCInteraction: Can't enter PC, camera or focus missing.");
            return;
        }

        _usingPC = true;
        _isTransitioning = true;
        Debug.Log("MainPCInteraction: EnterPC");

        // ✅ Tutorial flag (safe: only applies if tutorial is enabled)
        if (TutorialGate.enabled)
            TutorialGate.pcEntered = true;

        // Stop player movement/look immediately
        PlayerController.inputEnabled = false;

        // Clear held inputs so nothing "carries over"
        Input.ResetInputAxes();

        // SHOW CURSOR for clicking on the PC UI
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        // Tell GameManager to insert card or show card
        if (GameManager.Instance != null)
        {
            Debug.Log("MainPCInteraction: Calling GameManager.InteractWithMainPC()");
            GameManager.Instance.InteractWithMainPC();
        }

        // Save camera pose & move to monitor
        _camOriginalPos = _cameraTransform.position;
        _camOriginalRot = _cameraTransform.rotation;

        if (_camRoutine != null)
            StopCoroutine(_camRoutine);

        _camRoutine = StartCoroutine(EnterRoutine());
    }

    private System.Collections.IEnumerator EnterRoutine()
    {
        yield return StartCoroutine(MoveCamera(
            _camOriginalPos,
            _camOriginalRot,
            cameraFocusPoint.position,
            cameraFocusPoint.rotation
        ));

        _isTransitioning = false;
    }

    public void ExitPC()
    {
        if (!_usingPC) return;

        _usingPC = false;
        _isTransitioning = true;
        Debug.Log("MainPCInteraction: ExitPC");

        // ✅ Tutorial flag (safe: only applies if tutorial is enabled)
        if (TutorialGate.enabled)
            TutorialGate.pcExited = true;

        // IMPORTANT: keep input disabled until camera has finished returning
        PlayerController.inputEnabled = false;

        // Clear held inputs (WASD especially) so the player doesn’t slide instantly
        Input.ResetInputAxes();

        // If not paused, HIDE & LOCK cursor for normal gameplay.
        // If paused, let the pause menu keep it visible/unlocked.
        if (!PauseMenu.isPaused)
        {
            Cursor.visible = false;
            Cursor.lockState = CursorLockMode.Locked;
        }

        // Hide PC UI if it's open
        if (GameManager.Instance != null && GameManager.Instance.uiManager != null)
        {
            GameManager.Instance.uiManager.HideCardPanel();
        }

        if (_cameraTransform == null)
        {
            _isTransitioning = false;
            // Re-enable input if we can
            PlayerController.inputEnabled = !PauseMenu.isPaused;
            return;
        }

        if (_camRoutine != null)
            StopCoroutine(_camRoutine);

        _camRoutine = StartCoroutine(ExitRoutine());
    }

    private System.Collections.IEnumerator ExitRoutine()
    {
        yield return StartCoroutine(MoveCamera(
            _cameraTransform.position,
            _cameraTransform.rotation,
            _camOriginalPos,
            _camOriginalRot
        ));

        // Only AFTER camera is back, allow movement/look again
        PlayerController.inputEnabled = !PauseMenu.isPaused;

        // Clear again to prevent immediate movement the first frame back
        Input.ResetInputAxes();

        _isTransitioning = false;
    }

    private System.Collections.IEnumerator MoveCamera(
        Vector3 startPos, Quaternion startRot,
        Vector3 endPos, Quaternion endRot)
    {
        float t = 0f;
        float duration = Mathf.Max(0.01f, cameraMoveTime);

        while (t < 1f)
        {
            t += Time.deltaTime / duration;
            float s = Mathf.SmoothStep(0f, 1f, t);

            _cameraTransform.position = Vector3.Lerp(startPos, endPos, s);
            _cameraTransform.rotation = Quaternion.Slerp(startRot, endRot, s);

            yield return null;
        }

        _cameraTransform.position = endPos;
        _cameraTransform.rotation = endRot;
    }
}
