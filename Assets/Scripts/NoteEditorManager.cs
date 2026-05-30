using UnityEngine;
using UnityEngine.UI;

public class NoteEditorManager : MonoBehaviour
{
    public static NoteEditorManager Instance;
    [Header("Daily Calendar")]
    public Toggle calendarToggle;
    public InputField dueDateInput;
    public InputField dueTimeInput;
    public GameObject editorPanel;
    public InputField titleInput;
    public InputField taskInput;
    [Header("Location Context")]
    public string selectedLocationLabel = "Other";
    public Text selectedLocationText;
    private NoteInteraction currentNote;
    private string selectedDueDate = "";
    private string selectedDueTime = "";
    private void Awake()
    {
        Instance = this;
        editorPanel.SetActive(false);
    }
    public void SetCalendarDateTime(string date, string time)
    {
        selectedDueDate = date;
        selectedDueTime = time;

        if (dueDateInput != null)
        {
            dueDateInput.text = date;
        }

        if (dueTimeInput != null)
        {
            dueTimeInput.text = time;
        }

        Debug.Log("Calendar date/time selected: " + date + " " + time);
    }
    public void OpenEditor(NoteInteraction note)
    {
        currentNote = note;
        selectedDueDate = note.dueDate;
        selectedDueTime = note.dueTime;
        titleInput.text = note.titleText.text;

        if (note.taskListManager != null)
        {
            taskInput.text = note.taskListManager.GetTasksForEditor();
        }
        else
        {
            taskInput.text = note.taskText.text;
        }
        if (calendarToggle != null)
        {
            calendarToggle.isOn = note.showInDailyCalendar;
        }

        if (dueDateInput != null)
        {
            dueDateInput.text = note.dueDate;
        }

        if (dueTimeInput != null)
        {
            dueTimeInput.text = note.dueTime;
        }
        selectedLocationLabel = note.locationLabel;

        if (string.IsNullOrEmpty(selectedLocationLabel))
        {
            selectedLocationLabel = "Other";
        }

        UpdateSelectedLocationText();

        editorPanel.SetActive(true);
    }
    public void SelectDesk()
    {
        SetLocationLabel("Desk");
    }

    public void SelectKitchen()
    {
        SetLocationLabel("Kitchen");
    }

    public void SelectDoor()
    {
        SetLocationLabel("Door");
    }

    public void SelectComputer()
    {
        SetLocationLabel("Computer");
    }

    public void SelectOther()
    {
        SetLocationLabel("Other");
    }

    private void SetLocationLabel(string label)
    {
        selectedLocationLabel = label;
        UpdateSelectedLocationText();

        Debug.Log("Selected note location: " + selectedLocationLabel);
    }

    private void UpdateSelectedLocationText()
    {
        if (selectedLocationText != null)
        {
            selectedLocationText.text = "Selected location: " + selectedLocationLabel;
        }
    }
    public void SaveEditor()
    {
        currentNote.dueDate = selectedDueDate;
        currentNote.dueTime = selectedDueTime;
        currentNote.showInDailyCalendar = calendarToggle != null && calendarToggle.isOn;
        if (currentNote != null)
        {
            currentNote.titleText.text = titleInput.text;

            if (currentNote.taskListManager != null)
            {
                currentNote.taskListManager.BuildFromRawText(taskInput.text);
            }
            else
            {
                currentNote.taskText.text = taskInput.text;
            }
            currentNote.locationLabel = selectedLocationLabel;
            if (calendarToggle != null)
            {
                currentNote.showInDailyCalendar = calendarToggle.isOn;
            }

            if (dueDateInput != null)
            {
                currentNote.dueDate = dueDateInput.text;
            }

            if (dueTimeInput != null)
            {
                currentNote.dueTime = dueTimeInput.text;
            }
            currentNote.SaveNote();
        }

        editorPanel.SetActive(false);
    }

    private string FormatTasks(string rawText)
    {
        string[] lines = rawText.Split('\n');
        string result = "";

        foreach (string line in lines)
        {
            string cleanLine = line.Trim();

            if (cleanLine.Length > 0)
            {
                if (!cleanLine.StartsWith("☐") && !cleanLine.StartsWith("☑"))
                {
                    result += "☐ " + cleanLine + "\n";
                }
                else
                {
                    result += cleanLine + "\n";
                }
            }
        }

        return result.TrimEnd();
    }

    public void CancelEditor()
    {
        editorPanel.SetActive(false);
    }
}