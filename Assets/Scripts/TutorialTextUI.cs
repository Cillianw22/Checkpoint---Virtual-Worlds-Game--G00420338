using UnityEngine;
using System.Collections;
using TMPro;

public class TutorialTextUI : MonoBehaviour
{
    public TextMeshProUGUI tutorialText;

    [Header("Typewriter")]
    public bool useTypewriter = true;
    public float typeSpeed = 0.02f;

    [Header("Auto Hide")]
    public bool autoHide = false;
    public float autoHideDelay = 4f;

    private Coroutine _typing;
    private Coroutine _autoHideRoutine;

    private void Awake()
    {
        if (tutorialText != null)
            tutorialText.text = "";
    }

    public void Clear()
    {
        StopAllCoroutines();
        if (tutorialText != null)
            tutorialText.text = "";
    }

    public void Show(string msg)
    {
        StopAllCoroutines();

        if (tutorialText == null) return;

        if (!useTypewriter)
        {
            tutorialText.text = msg;
        }
        else
        {
            _typing = StartCoroutine(TypeRoutine(msg));
        }

        if (autoHide)
        {
            _autoHideRoutine = StartCoroutine(AutoHideRoutine());
        }
    }

    private IEnumerator TypeRoutine(string msg)
    {
        tutorialText.text = "";

        for (int i = 0; i < msg.Length; i++)
        {
            tutorialText.text += msg[i];
            yield return new WaitForSeconds(typeSpeed);
        }

        _typing = null;
    }

    private IEnumerator AutoHideRoutine()
    {
        yield return new WaitForSeconds(autoHideDelay);
        Clear();
    }
}
