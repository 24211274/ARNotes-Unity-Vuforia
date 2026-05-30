using UnityEngine;
using UnityEngine.UI;

public class SavedNoteCard3D : MonoBehaviour
{
    [Header("UI")]
    public Text titleText;
    public Text detailsText;
    public Text hintText;

    [Header("Feedback")]
    public Renderer cardRenderer;
    public Color normalColor = Color.white;
    public Color focusColor = new Color(0.85f, 0.95f, 1f);

    private Vector3 originalScale;

    private void Awake()
    {
        originalScale = transform.localScale;

        if (cardRenderer != null)
        {
            cardRenderer.material.color = normalColor;
        }
    }

    public void ShowCard(string title, string details)
    {
        gameObject.SetActive(true);

        if (titleText != null)
        {
            titleText.text = title;
        }

        if (detailsText != null)
        {
            detailsText.text = details;
        }

        if (hintText != null)
        {
            hintText.text = "Hold gaze to load";
        }
    }

    public void HideCard()
    {
        gameObject.SetActive(false);
    }

    public void SetFocus(bool focused, float progress)
    {
        if (focused)
        {
            transform.localScale = originalScale * 1.05f;

            if (cardRenderer != null)
            {
                cardRenderer.material.color = focusColor;
            }

            if (hintText != null)
            {
                hintText.text = "Loading... " + Mathf.RoundToInt(progress * 100f) + "%";
            }
        }
        else
        {
            transform.localScale = originalScale;

            if (cardRenderer != null)
            {
                cardRenderer.material.color = normalColor;
            }

            if (hintText != null)
            {
                hintText.text = "Hold gaze to load";
            }
        }
    }
}