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

        transform.localPosition = data.position;
        transform.localRotation = Quaternion.Euler(data.rotation);
        transform.localScale = data.scale;

        VoiceNoteRecorder recorder = GetComponent<VoiceNoteRecorder>();

        if (recorder != null && !string.IsNullOrEmpty(voiceFilePath))
        {
            recorder.LoadVoiceNote(voiceFilePath);
        }
    }
    public void DeleteNote()
    {
        Debug.Log("Delete button clicked");

        LocalNoteDatabase.DeleteNote(noteId);
        if (FeedbackManager.Instance != null)
        {
            FeedbackManager.Instance.PlaySuccess("Note deleted");
        }
        Destroy(gameObject);
    }

    public void ChangeColor()
    {
        Debug.Log("Color button clicked");

        colorIndex++;

        if (colorIndex > 2)
        {
            colorIndex = 0;
        }

        if (colorIndex == 0)
        {
            noteRenderer.material = yellowMaterial;
        }
        else if (colorIndex == 1)
        {
            noteRenderer.material = blueMaterial;
        }
        else if (colorIndex == 2)
        {
            noteRenderer.material = pinkMaterial;
        }
        if (FeedbackManager.Instance != null)
        {
            FeedbackManager.Instance.ShowStatus("Color changed");
        }
    }

    public void SaveNote()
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
        data.locationLabel = locationLabel;

        Color currentColor = noteRenderer.material.color;
        data.colorHex = "#" + ColorUtility.ToHtmlStringRGBA(currentColor);

        data.position = transform.localPosition;
        data.rotation = transform.localRotation.eulerAngles;
        data.scale = transform.localScale;

        SavedNoteData existingNote = LocalNoteDatabase.GetNoteById(noteId);

        if (existingNote != null && !string.IsNullOrEmpty(existingNote.createdDate))
        {
            data.createdDate = existingNote.createdDate;
        }
        else
        {
            data.createdDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        }

        data.lastModifiedDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

        LocalNoteDatabase.SaveOrUpdateNote(data);

        Debug.Log("Saved note title: " + data.title);
        Debug.Log("Saved note location: " + data.locationLabel);
        if (FeedbackManager.Instance != null)
        {
            FeedbackManager.Instance.PlaySuccess("Note saved successfully");
        }
    }
}