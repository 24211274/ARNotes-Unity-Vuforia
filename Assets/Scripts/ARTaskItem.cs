using UnityEngine;
using UnityEngine.UI;

public class ARTaskItem : MonoBehaviour
{
    [Header("UI")]
    public Text checkboxText;
    public Text labelText;

    [Header("State")]
    public bool isChecked = false;

    [Header("Feedback")]
    public Color normalColor = Color.black;
    public Color checkedColor = Color.gray;
    public Color focusColor = new Color(0.1f, 0.4f, 1f);

    private Vector3 originalScale;

    private void Awake()
    {
        originalScale = transform.localScale;
        RefreshVisual();
    }

    public void ToggleChecked()
    {
        isChecked = !isChecked;
        RefreshVisual();
        if (FeedbackManager.Instance != null)
        {
            if (isChecked)
            {
                FeedbackManager.Instance.PlaySuccess("Task completed: " + GetTaskLabel());
            }
            else
            {
                FeedbackManager.Instance.ShowStatus("Task unchecked: " + GetTaskLabel());
            }
        }
        Debug.Log("Task toggled: " + GetTaskLabel() + " = " + isChecked);
    }

    public void SetFocus(bool focused)
    {
        if (focused)
        {
            transform.localScale = originalScale * 1.08f;

            if (labelText != null)
            {
                labelText.color = focusColor;
            }

            if (checkboxText != null)
            {
                checkboxText.color = focusColor;
            }
        }
        else
        {
            transform.localScale = originalScale;
            RefreshVisual();
        }
    }

    public void SetTask(string taskLabel, bool checkedState)
    {
        isChecked = checkedState;

        if (labelText != null)
        {
            labelText.text = taskLabel;
        }

        RefreshVisual();
        gameObject.SetActive(true);
    }

    public string GetTaskLabel()
    {
        if (labelText == null)
        {
            return "";
        }

        return labelText.text.Trim();
    }

    public string GetSavedLine()
    {
        string symbol = isChecked ? "☑" : "☐";
        return symbol + " " + GetTaskLabel();
    }

    private void RefreshVisual()
    {
        if (checkboxText != null)
        {
            checkboxText.text = isChecked ? "☑" : "☐";
        }

        if (labelText != null)
        {
            labelText.color = isChecked ? checkedColor : normalColor;
        }

        if (checkboxText != null)
        {
            checkboxText.color = isChecked ? checkedColor : normalColor;
        }
    }
}