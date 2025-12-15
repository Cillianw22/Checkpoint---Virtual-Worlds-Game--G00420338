using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class DialogueChoiceUI : MonoBehaviour
{
    [Header("Root")]
    public GameObject root; // set this to the panel object (or leave null = this object)

    [Header("Choices (5)")]
    public List<TextMeshProUGUI> choiceTexts = new List<TextMeshProUGUI>(5);

    [Header("Style")]
    public string normalPrefix = "   ";
    public string selectedPrefix = "▶  ";
    public bool boldSelected = true;

    private int _index = 0;
    private bool _active = false;
    private Action<int> _onPicked;

    private void Awake()
    {
        HideImmediate();
    }

    private void Update()
    {
        if (!_active) return;

        if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
        {
            _index = Mathf.Max(0, _index - 1);
            Refresh();
        }
        else if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow))
        {
            _index = Mathf.Min(choiceTexts.Count - 1, _index + 1);
            Refresh();
        }

        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.E))
        {
            Pick(_index);
        }

        // Optional quick-pick 1-5
        if (Input.GetKeyDown(KeyCode.Alpha1)) Pick(0);
        if (Input.GetKeyDown(KeyCode.Alpha2)) Pick(1);
        if (Input.GetKeyDown(KeyCode.Alpha3)) Pick(2);
        if (Input.GetKeyDown(KeyCode.Alpha4)) Pick(3);
        if (Input.GetKeyDown(KeyCode.Alpha5)) Pick(4);
    }

    public void Show(IList<string> options, Action<int> onPicked)
    {
        _onPicked = onPicked;
        _active = true;

        if (root != null) root.SetActive(true);
        else gameObject.SetActive(true);

        for (int i = 0; i < choiceTexts.Count; i++)
        {
            if (choiceTexts[i] == null) continue;

            if (i < options.Count)
            {
                choiceTexts[i].gameObject.SetActive(true);
                choiceTexts[i].text = options[i];
            }
            else
            {
                choiceTexts[i].gameObject.SetActive(false);
            }
        }

        _index = 0;
        Refresh();

        Input.ResetInputAxes();
    }

    public void Hide()
    {
        _active = false;
        _onPicked = null;

        if (root != null) root.SetActive(false);
        else gameObject.SetActive(false);
    }

    private void HideImmediate()
    {
        _active = false;
        _onPicked = null;

        if (root != null) root.SetActive(false);
        gameObject.SetActive(false);
    }

    private void Pick(int i)
    {
        if (!_active) return;
        if (i < 0 || i >= choiceTexts.Count) return;

        var t = choiceTexts[i];
        if (t == null || !t.gameObject.activeSelf) return;

        Hide();
        _onPicked?.Invoke(i);
    }

    private void Refresh()
    {
        for (int i = 0; i < choiceTexts.Count; i++)
        {
            var t = choiceTexts[i];
            if (t == null || !t.gameObject.activeSelf) continue;

            string baseText = StripPrefixes(t.text);
            bool selected = (i == _index);

            string prefix = selected ? selectedPrefix : normalPrefix;
            if (selected && boldSelected)
                t.text = prefix + "<b>" + baseText + "</b>";
            else
                t.text = prefix + baseText;
        }
    }

    private string StripPrefixes(string s)
    {
        s = s.Replace("<b>", "").Replace("</b>", "");
        if (s.StartsWith(selectedPrefix)) s = s.Substring(selectedPrefix.Length);
        if (s.StartsWith(normalPrefix)) s = s.Substring(normalPrefix.Length);
        return s;
    }
}
