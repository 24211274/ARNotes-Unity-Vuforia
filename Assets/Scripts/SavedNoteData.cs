using System;
using UnityEngine;

[Serializable]
public class SavedNoteData
{
    public string noteId;

    public string title;
    public string tasks;
    public string colorHex;
    public string voiceFilePath;
    public string voiceDownloadUrl;

    public string locationLabel;

    public string dueDate;
    public string dueTime;
    public bool showInDailyCalendar;

    public string createdDate;
    public string lastModifiedDate;

    public Vector3 position;
    public Vector3 rotation;
    public Vector3 scale;
}