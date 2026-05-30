using System;
using UnityEngine;
using UnityEngine.UI;

public class CalendarPickerManager : MonoBehaviour
{
    [Header("Panel")]
    public GameObject calendarPickerPanel;

    [Header("Inputs")]
    public InputField dateInput;
    public InputField timeInput;

    [Header("Editor Integration")]
    public NoteEditorManager noteEditorManager;
    public Text calendarSummaryText;

    private void Start()
    {
        if (calendarPickerPanel != null)
        {
            calendarPickerPanel.SetActive(false);
        }
    }

    public void OpenPicker()
    {
        if (calendarPickerPanel != null)
        {
            calendarPickerPanel.SetActive(true);
        }

        if (string.IsNullOrWhiteSpace(dateInput.text))
        {
            dateInput.text = DateTime.Now.ToString("yyyy-MM-dd");
        }

        if (string.IsNullOrWhiteSpace(timeInput.text))
        {
            timeInput.text = DateTime.Now.AddHours(1).ToString("HH:mm");
        }
    }

    public void ClosePicker()
    {
        if (calendarPickerPanel != null)
        {
            calendarPickerPanel.SetActive(false);
        }
    }

    public void SetToday()
    {
        dateInput.text = DateTime.Now.ToString("yyyy-MM-dd");
    }

    public void SetTomorrow()
    {
        dateInput.text = DateTime.Now.AddDays(1).ToString("yyyy-MM-dd");
    }

    public void SetPlusOneHour()
    {
        DateTime target = DateTime.Now.AddHours(1);
        dateInput.text = target.ToString("yyyy-MM-dd");
        timeInput.text = target.ToString("HH:mm");
    }

    public void SetMorning()
    {
        timeInput.text = "09:00";
    }

    public void SetEvening()
    {
        timeInput.text = "18:00";
    }

    public void ApplyDateTime()
    {
        string date = dateInput.text.Trim();
        string time = timeInput.text.Trim();

        if (!IsValidDate(date))
        {
            ShowError("Invalid date. Use yyyy-MM-dd");
            return;
        }

        if (!IsValidTime(time))
        {
            ShowError("Invalid time. Use HH:mm");
            return;
        }

        if (noteEditorManager != null)
        {
            noteEditorManager.SetCalendarDateTime(date, time);
        }

        if (calendarSummaryText != null)
        {
            calendarSummaryText.text = date + " " + time;
        }

        if (FeedbackManager.Instance != null)
        {
            FeedbackManager.Instance.PlaySuccess("Date and time selected");
        }

        ClosePicker();
    }

    private bool IsValidDate(string date)
    {
        return DateTime.TryParseExact(
            date,
            "yyyy-MM-dd",
            null,
            System.Globalization.DateTimeStyles.None,
            out _
        );
    }

    private bool IsValidTime(string time)
    {
        return DateTime.TryParseExact(
            time,
            "HH:mm",
            null,
            System.Globalization.DateTimeStyles.None,
            out _
        );
    }

    private void ShowError(string message)
    {
        if (FeedbackManager.Instance != null)
        {
            FeedbackManager.Instance.PlayError(message);
        }

        Debug.LogWarning(message);
    }
}