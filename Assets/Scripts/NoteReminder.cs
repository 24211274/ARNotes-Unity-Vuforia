using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class NoteReminder : MonoBehaviour
{
    [Header("Reminder Settings")]
    public float reminderSeconds = 10f;

    [Header("UI")]
    public GameObject reminderPanel;
    public Text reminderText;

    [Header("Visual Feedback")]
    public Renderer noteRenderer;
    public Color reminderColor = Color.red;

    [Header("Audio")]
    public AudioSource reminderAudio;

    private Color originalColor;
    private Coroutine reminderCoroutine;

    private void Awake()
    {
        if (noteRenderer != null)
        {
            originalColor = noteRenderer.material.color;
        }

        if (reminderPanel != null)
        {
            reminderPanel.SetActive(false);
        }
    }

    public void SetReminder()
    {
        if (reminderCoroutine != null)
        {
            StopCoroutine(reminderCoroutine);
        }

        reminderCoroutine = StartCoroutine(ReminderTimer());

        Debug.Log("Reminder set for " + reminderSeconds + " seconds.");
    }

    private IEnumerator ReminderTimer()
    {
        yield return new WaitForSeconds(reminderSeconds);

        TriggerReminder();
    }

    private void TriggerReminder()
    {
        Debug.Log("Reminder triggered.");

        if (noteRenderer != null)
        {
            noteRenderer.material.color = reminderColor;
        }

        if (reminderPanel != null)
        {
            reminderPanel.SetActive(true);
        }

        if (reminderText != null)
        {
            reminderText.text = "Reminder: Check your AR note!";
        }

        if (reminderAudio != null)
        {
            reminderAudio.Play();
        }

        Handheld.Vibrate();
    }

    public void CloseReminder()
    {
        if (reminderPanel != null)
        {
            reminderPanel.SetActive(false);
        }

        if (noteRenderer != null)
        {
            noteRenderer.material.color = originalColor;
        }

        Debug.Log("Reminder closed.");
    }
}