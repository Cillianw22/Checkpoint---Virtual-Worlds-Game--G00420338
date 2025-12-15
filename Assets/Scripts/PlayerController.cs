using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public static bool inputEnabled = true;   // GLOBAL toggle used by other scripts

    public float moveSpeed = 5f;
    public float mouseSensitivity = 2f;
    public Transform cameraTransform;

    private float pitch = 0f;

    private void Update()
    {
        // If the game is paused or input is disabled (PC / menu), do nothing
        if (Time.timeScale == 0f || !inputEnabled)
            return;

        HandleMovement();
        HandleLook();
    }

    void HandleMovement()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float z = Input.GetAxisRaw("Vertical");

        Vector3 move = transform.right * x + transform.forward * z;
        transform.position += move * moveSpeed * Time.deltaTime;
    }

    void HandleLook()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        // Horizontal rotation (body)
        transform.Rotate(Vector3.up * mouseX);

        // Vertical rotation (camera only)
        pitch -= mouseY;
        pitch = Mathf.Clamp(pitch, -75f, 75f);

        if (cameraTransform != null)
        {
            cameraTransform.localRotation = Quaternion.Euler(pitch, 0f, 0f);
        }
    }
}
