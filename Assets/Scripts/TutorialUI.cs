using UnityEngine;
using TMPro;

public class TutorialUI : MonoBehaviour
{
    public GameObject panel;
    public TextMeshProUGUI text;
    public float autoHideTime = 1.5f;

    private float _hideAt;

    private void Awake()
    {
        if (panel != null)
            panel.SetActive(false);
    }

    private void Update()
    {
        if (panel.activeSelf && Time.time >= _hideAt)
            panel.SetActive(false);
    }

    public void Show(string msg)
    {
        if (panel == null || text == null) return;

        text.text = msg;
        panel.SetActive(true);
        _hideAt = Time.time + autoHideTime;
    }
}
