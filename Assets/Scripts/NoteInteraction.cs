using System;
using UnityEngine;
using UnityEngine.UI;

public class NoteInteraction : MonoBehaviour
{
    [Header("Note ID")]
    public string noteId;
    public string voiceFilePath;
    [Header("Context")]
    public string locationLabel = "Other";
    [Header("Text")]
    public Text titleText;
    public Text taskText;
    [Header("Task List")]
    public TaskListManager taskListManager;
    [Header("Visual")]
    public Renderer noteRenderer;
    public Material yellowMaterial;
    public Material blueMaterial;
    public Material pinkMaterial;
    [Header("Calendar")]
    public string dueDate;
    public string dueTime;
    public bool showInDailyCalendar = false;
    public string voiceDownloadUrl;
    private int colorIndex = 0;

    private void Awake()
    {
        if (string.IsNullOrEmpty(noteId))
        {
            noteId = System.Guid.NewGuid().ToString();
        }

        if (string.IsNullOrEmpty(locationLabel))
        {
            locationLabel = "Other";
        }
    }

    public void EditNote()
    {
        Debug.Log("Edit button clicked");

        if (NoteEditorManager.Instance != null)
        {
            NoteEditorManager.Instance.OpenEditor(this);
        }
        if (FeedbackManager.Instance != null)
        {
            FeedbackManager.Instance.ShowStatus("Edit mode opened");
        }
    }
    public void ApplyLoadedData(SavedNoteData data)
    {
        noteId = data.noteId;
        locationLabel = data.locationLabel;

        if (string.IsNullOrEmpty(locationLabel))
        {
            locationLabel = "Other";
        }

        voiceFilePath = data.voiceFilePath;

        if (titleText != null)
        {
            titleText.text = data.title;
        }

        if (taskListManager != null)
        {
            taskListManager.ApplySavedTasks(data.tasks);
        }
        else if (taskText != null)
        {
            taskText.text = data.tasks;
        }

        if (noteRenderer != null && !string.IsNullOrEmpty(data.colorHex))
        {
            Color loadedColor;

            if (ColorUtility.TryParseHtmlString(data.colorHex, out loadedColor))
            {
                noteRenderer.material.color = loadedColor;
            }
        }
        dueDate = data.dueDate;
        dueTime = data.dueTime;
        voiceDownloadUrl = data.voiceDownloadUrl;
        showInDailyCalendar = data.showInDailyCalendar;
        //transform.localPosition = data.position;
        //transform.localRotation = Quaternion.Euler(data.rotation);
        //transform.localScale = data.scale;

        VoiceNoteRecorder recorder = GetComponent<VoiceNoteRecorder>();

        if (recorder != null)
        {
            if (!string.IsNullOrEmpty(voiceFilePath))
            {
                recorder.LoadVoiceNote(voiceFilePath);
            }

            if (!string.IsNullOrEmpty(voiceDownloadUrl))
            {
                recorder.LoadCloudVoiceNoteUrl(voiceDownloadUrl);
            }
        }
    }
    public async void DeleteNote()
    {
        Debug.Log("Delete button clicked");

        await CloudNoteDatabase.DeleteNote(noteId);
        if (FeedbackManager.Instance != null)
        {
            FeedbackManager.Instance.PlaySuccess("Note deleted");
        }
        Destroy(gameObject);
    }

    public void ChangeColor()
    {
        Debug.Log("ChangeColor() executed");

        if (noteRenderer == null)
        {
            Debug.LogWarning("Cannot change color: noteRenderer is not assigned.");
            return;
        }

        colorIndex++;

        if (colorIndex > 2)
        {
            colorIndex = 0;
        }

        if (colorIndex == 0 && yellowMaterial != null)
        {
            noteRenderer.material = yellowMaterial;
            Debug.Log("Changed note color to Yellow");
        }
        else if (colorIndex == 1 && blueMaterial != null)
        {
            noteRenderer.material = blueMaterial;
            Debug.Log("Changed note color to Blue");
        }
        else if (colorIndex == 2 && pinkMaterial != null)
        {
            noteRenderer.material = pinkMaterial;
            Debug.Log("Changed note color to Pink");
        }
        else
        {
            Debug.LogWarning("Color material is missing.");
        }

        if (FeedbackManager.Instance != null)
        {
            FeedbackManager.Instance.ShowStatus("Color changed");
        }
    }

    public async void SaveNote()
    {
        try
        {
            Debug.Log("Save button clicked");

            SavedNoteData data = new SavedNoteData();

            data.noteId = noteId;
            data.title = titleText.text;

            if (taskListManager != null)
            {
                data.tasks = taskListManager.GetTasksText();
            }
            else if (taskText != null)
            {
                data.tasks = taskText.text;
            }

            data.voiceFilePath = voiceFilePath;
            data.voiceDownloadUrl = voiceDownloadUrl;
            data.locationLabel = locationLabel;

            data.dueDate = dueDate;
            data.dueTime = dueTime;
            data.showInDailyCalendar = showInDailyCalendar;

            if (noteRenderer != null)
            {
                Color currentColor = noteRenderer.material.color;
                data.colorHex = "#" + ColorUtility.ToHtmlStringRGBA(currentColor);
            }

            data.position = transform.localPosition;
            data.rotation = transform.localRotation.eulerAngles;
            data.scale = transform.localScale;

            data.lastModifiedDate = System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

            if (string.IsNullOrEmpty(data.createdDate))
            {
                data.createdDate = System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            }

            await CloudNoteDatabase.SaveOrUpdateNote(data);

            if (FeedbackManager.Instance != null)
            {
                FeedbackManager.Instance.PlaySuccess("Note saved to cloud");
            }

            Debug.Log("Note saved to cloud: " + data.title);
        }
        catch (System.Exception e)
        {
            Debug.LogError("SaveNote failed: " + e.Message);

            if (FeedbackManager.Instance != null)
            {
                FeedbackManager.Instance.PlayError("Save failed");
            }
        }
    }
}