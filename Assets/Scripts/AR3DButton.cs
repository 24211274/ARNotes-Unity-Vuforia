using UnityEngine;

public enum ARButtonAction
{
    Edit,
    Delete,
    Color,
    Save,
    Voice,
    Reminder
}

public class AR3DButton : MonoBehaviour
{
    public ARButtonAction action;
    public NoteInteraction targetNote;

    [Header("Feedback")]
    public Color focusColor = Color.yellow;

    private Vector3 originalScale;
    private Renderer buttonRenderer;
    private Color originalColor;
    
    private bool canChangeMaterialColor = false;

    private void Awake()
    {
        originalScale = transform.localScale;

        if (buttonRenderer != null && buttonRenderer.material != null && buttonRenderer.material.HasProperty("_Color"))
        {
            originalColor = buttonRenderer.material.color;
            canChangeMaterialColor = true;
        }
        else
        {
            canChangeMaterialColor = false;
        }
    }

    public void Press()
    {
        if (FeedbackManager.Instance != null)
        {
            FeedbackManager.Instance.PlayClick();
        }
        Debug.Log("3D Button pressed: " + action);

        PlayPressFeedback();

        if (targetNote == null)
        {
            Debug.LogWarning("Target Note is not assigned on " + gameObject.name);
            return;
        }

        if (action == ARButtonAction.Edit)
        {
            targetNote.EditNote();

            if (FeedbackManager.Instance != null)
            {
                FeedbackManager.Instance.ShowStatus("Edit mode opened");
            }
        }
        else if (action == ARButtonAction.Delete)
        {
            targetNote.DeleteNote();

            if (FeedbackManager.Instance != null)
            {
                FeedbackManager.Instance.PlaySuccess("Note deleted");
            }
        }
        else if (action == ARButtonAction.Color)
        {
            targetNote.ChangeColor();

            if (FeedbackManager.Instance != null)
            {
                FeedbackManager.Instance.ShowStatus("Note color changed");
            }
        }
        else if (action == ARButtonAction.Save)
        {
            targetNote.SaveNote();

            if (FeedbackManager.Instance != null)
            {
                FeedbackManager.Instance.PlaySuccess("Note saved");
            }
        }
        else if (action == ARButtonAction.Reminder)
        {
            NoteReminder reminder = targetNote.GetComponent<NoteReminder>();

            if (reminder != null)
            {
                reminder.SetReminder();

                if (FeedbackManager.Instance != null)
                {
                    FeedbackManager.Instance.PlaySuccess("Reminder set");
                }
            }
        }
    }

    //public void SetFocus(bool isFocused)
    //{
    //    if (isFocused)
    //    {
    //        transform.localScale = originalScale * 1.15f;

    //        if (canChangeMaterialColor && buttonRenderer != null)
    //        {
    //            buttonRenderer.material.color = focusColor;
    //        }
    //    }
    //    else
    //    {
    //        transform.localScale = originalScale;

    //        if (canChangeMaterialColor && buttonRenderer != null)
    //        {
    //            buttonRenderer.material.color = originalColor;
    //        }
    //    }
    //}
    public void SetFocus(bool isFocused)
    {
        if (isFocused)
        {
            transform.localScale = originalScale * 2;
        }
        else
        {
            transform.localScale = originalScale;
        }
    }
    private void PlayPressFeedback()
    {
        transform.localScale = originalScale * 1.3f;
        Invoke(nameof(ResetPressFeedback), 0.12f);
    }

    private void ResetPressFeedback()
    {
        transform.localScale = originalScale;

        if (buttonRenderer != null)
        {
            buttonRenderer.material.color = originalColor;
        }
    }
}