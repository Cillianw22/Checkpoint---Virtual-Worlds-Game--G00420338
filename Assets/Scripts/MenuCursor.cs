using UnityEngine;

public class MenuCursor : MonoBehaviour
{
    private void OnEnable()
    {
        // If you paused gameplay with Time.timeScale = 0, make sure menus aren't stuck
        Time.timeScale = 1f;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}
