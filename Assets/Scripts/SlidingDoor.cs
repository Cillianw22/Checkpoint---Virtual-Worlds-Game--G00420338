using UnityEngine;

public class SlidingDoor : MonoBehaviour
{
    [Header("Door Panel")]
    public Transform doorPanel;         // the sliding mesh
    public Vector3 openOffset = new Vector3(0, 2.5f, 0);  // how far up it moves
    public float speed = 3f;

    [Header("Auto Close")]
    public float closeDelay = 2f;       // time before closing

    private Vector3 _closedPos;
    private Vector3 _openPos;
    private bool _isOpen = false;
    private float _closeTimer = 0f;

    private void Start()
    {
        if (doorPanel == null)
        {
            Debug.LogError("SlidingDoor: doorPanel not assigned on " + name);
            enabled = false;
            return;
        }

        _closedPos = doorPanel.localPosition;
        _openPos = _closedPos + openOffset;
    }

    private void Update()
    {
        if (_isOpen)
        {
            // Move door upward
            doorPanel.localPosition = Vector3.Lerp(
                doorPanel.localPosition,
                _openPos,
                Time.deltaTime * speed
            );

            // countdown to closing
            _closeTimer -= Time.deltaTime;
            if (_closeTimer <= 0f)
            {
                _isOpen = false;
            }
        }
        else
        {
            // Move door back down (closing)
            doorPanel.localPosition = Vector3.Lerp(
                doorPanel.localPosition,
                _closedPos,
                Time.deltaTime * speed
            );
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        // Open for either Visitor OR Player
        bool isVisitor = other.GetComponentInParent<Visitor>() != null;
        bool isPlayer = other.GetComponentInParent<PlayerController>() != null;

        if (isVisitor || isPlayer)
        {
            _isOpen = true;
            _closeTimer = closeDelay;
            // Debug.Log("Door triggered by: " + other.name);
        }
    }
}
