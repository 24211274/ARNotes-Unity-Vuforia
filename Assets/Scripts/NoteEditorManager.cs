using UnityEngine;
using UnityEngine.UI;

public class NoteEditorManager : MonoBehaviour
{
    public static NoteEditorManager Instance;

    public GameObject editorPanel;
    public InputField titleInput;
    public InputField taskInput;
    [Header("Location Context")]
    public string selectedLocationLabel = "Other";
    public Text selectedLocationText;
    private NoteInteraction currentNote;

    private void Awake()
    {
        Instance = this;
        editorPanel.SetActive(false);
    }

    public void OpenEditor(NoteInteraction note)
    {
        currentNote = note;

        titleInput.text = note.titleText.text;

        if (note.taskListManager != null)
        {
            taskInput.text = note.taskListManager.GetTasksForEditor();
        }
        else
        {
            taskInput.text = note.taskText.text;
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