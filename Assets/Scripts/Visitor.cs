using UnityEngine;

public class Visitor : MonoBehaviour
{
    [Header("Identity")]
    public PersonData trueIdentity;
    [HideInInspector] public PersonData cardIdentity;
    [HideInInspector] public bool cardIsCorrect;

    [Header("Movement")]
    public Transform[] pathPoints;
    public float moveSpeed = 2f;
    public float arriveDistance = 0.1f;
    public float rotateSpeed = 5f;

    [Header("Animation")]
    public Animator animator;
    public string isWalkingParam = "IsWalking";
    public float walkSpeedThreshold = 0.05f;

    [Header("Desk Idle")]
    public float deskIdleTime = 2f;

    public enum FinishNotify { None, ArrivedAtDesk, ExitedThroughDoor }

    private int _currentIndex = 0;
    private bool _finishedPath = false;

    private bool _paused = false;
    private float _pauseTimer = 0f;

    private FinishNotify _finishNotify = FinishNotify.None;

    private Vector3 _lastPos;
    private bool _deskIdleDone = false;

    private void Awake()
    {
        if (animator == null)
        {
            Animator[] anims = GetComponentsInChildren<Animator>(true);
            foreach (var a in anims)
            {
                if (a.runtimeAnimatorController != null)
                {
                    animator = a;
                    break;
                }
            }
        }

        _lastPos = transform.position;
    }

    private void Update()
    {
        if (_finishedPath || pathPoints == null || pathPoints.Length == 0)
        {
            UpdateAnimation(0f);
            return;
        }

        if (_paused)
        {
            UpdateAnimation(0f);

            _pauseTimer -= Time.deltaTime;
            if (_pauseTimer <= 0f)
            {
                _paused = false;
                _currentIndex++;
                if (_currentIndex >= pathPoints.Length)
                    FinishPath();
            }
            return;
        }

        if (_currentIndex >= pathPoints.Length)
        {
            FinishPath();
            return;
        }

        Transform target = pathPoints[_currentIndex];
        if (target == null)
        {
            _currentIndex++;
            return;
        }

        // Move
        transform.position = Vector3.MoveTowards(
            transform.position,
            target.position,
            moveSpeed * Time.deltaTime
        );

        // Rotate
        Vector3 dir = target.position - transform.position;
        dir.y = 0f;
        if (dir.sqrMagnitude > 0.001f)
        {
            Quaternion lookRot = Quaternion.LookRotation(dir);
            transform.rotation = Quaternion.Slerp(transform.rotation, lookRot, Time.deltaTime * rotateSpeed);
        }

        // Animation speed
        float speed = (transform.position - _lastPos).magnitude / Mathf.Max(0.0001f, Time.deltaTime);
        _lastPos = transform.position;
        UpdateAnimation(speed);

        // Arrive
        if (Vector3.Distance(transform.position, target.position) <= arriveDistance)
        {
            // ✅ DESK CHECK BY NAME
            if (!_deskIdleDone && target.name == "PathPoint_Desk")
            {
                _deskIdleDone = true;
                _paused = true;
                _pauseTimer = Mathf.Max(0f, deskIdleTime);
                UpdateAnimation(0f);
                return;
            }

            _currentIndex++;
        }
    }

    private void UpdateAnimation(float speed)
    {
        if (animator == null) return;
        if (animator.runtimeAnimatorController == null) return;

        bool walking = speed >= walkSpeedThreshold;
        animator.SetBool(isWalkingParam, walking);
    }

    private void FinishPath()
    {
        if (_finishedPath) return;

        _finishedPath = true;
        UpdateAnimation(0f);

        if (GameManager.Instance == null) return;

        if (_finishNotify == FinishNotify.ArrivedAtDesk)
            GameManager.Instance.OnVisitorArrived(this);
        else if (_finishNotify == FinishNotify.ExitedThroughDoor)
            GameManager.Instance.OnVisitorExited(this);
    }

    public void SetPath(Transform[] newPath, FinishNotify notify)
    {
        pathPoints = newPath;
        _currentIndex = 0;
        _finishedPath = false;

        _paused = false;
        _pauseTimer = 0f;
        _deskIdleDone = false;

        _finishNotify = notify;
        _lastPos = transform.position;

        UpdateAnimation(0f);
    }

    // Backwards compatibility
    public void SetPath(Transform[] newPath, bool notifyOnFinish)
    {
        SetPath(newPath, notifyOnFinish ? FinishNotify.ArrivedAtDesk : FinishNotify.None);
    }
}
