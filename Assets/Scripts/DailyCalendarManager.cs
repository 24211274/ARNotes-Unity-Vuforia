using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DailyCalendarManager : MonoBehaviour
{
    [Header("UI")]
    public GameObject dailyCalendarPanel;
    public Text titleText;
    public Text contentText;

    [Header("Settings")]
    public string selectedDate;

    private void Awake()
    {
        if (dailyCalendarPanel != null)
        {
            dailyCalendarPanel.SetActive(false);
        }

        selectedDate = DateTime.Now.ToString("yyyy-MM-dd");
    }

    public void OpenTodayCalendar()
    {
        selectedDate = DateTime.Now.ToString("yyyy-MM-dd");
        ShowTasksForDate(selectedDate);
    }

    public async void ShowTasksForDate(string date)
    {
        if (dailyCalendarPanel != null)
        {
            dailyCalendarPanel.SetActive(true);
        }

        if (titleText != null)
        {
            titleText.text = "AR Tasks for " + date;
        }

        List<SavedNoteData> notes = await CloudNoteDatabase.LoadAllNotes();

        if (notes == null || notes.Count == 0)
        {
            SetContent("No saved AR tasks found.");
            return;
        }

        List<string> calendarLines = new List<string>();

        foreach (SavedNoteData note in notes)
        {
            if (!note.showInDailyCalendar)
            {
                continue;
            }

            if (note.dueDate != date)
            {
                continue;
            }

            string time = string.IsNullOrEmpty(note.dueTime) ? "No time" : note.dueTime;
            string location = string.IsNullOrEmpty(note.locationLabel) ? "Other" : note.locationLabel;
            int taskCount = CountTasks(note.tasks);

            calendarLines.Add(
                time + "  •  " + note.title +
                "\nLocation: " + location +
                "\nTasks: " + taskCount +
                "\n"
            );
        }

        if (calendarLines.Count == 0)
        {
            SetContent("No AR tasks scheduled for this date.");
            return;
        }

        SetContent(string.Join("\n", calendarLines));
    }

    public void CloseCalendar()
    {
        if (dailyCalendarPanel != null)
        {
            dailyCalendarPanel.SetActive(false);
        }
    }

    private int CountTasks(string tasks)
    {
        if (string.IsNullOrWhiteSpace(tasks))
        {
            return 0;
        }

        string[] lines = tasks.Split('\n');
        int count = 0;

        foreach (string line in lines)
        {
            if (!string.IsNullOrWhiteSpace(line))
            {
                count++;
            }
        }

        return count;
    }

    private void SetContent(string message)
    {
        if (contentText != null)
        {
            contentText.text = message;
        }

        if (FeedbackManager.Instance != null)
        {
            FeedbackManager.Instance.ShowStatus("Daily calendar updated");
        }
    }
}