using System.Collections.Generic;
using System.Threading.Tasks;
using Firebase;
using Firebase.Firestore;
using UnityEngine;

public static class CloudNoteDatabase
{
    private static FirebaseFirestore db;
    private static bool initialized = false;

    public static async Task Initialize()
    {
        if (initialized)
        {
            return;
        }

        DependencyStatus dependencyStatus = await FirebaseApp.CheckAndFixDependenciesAsync();

        if (dependencyStatus == DependencyStatus.Available)
        {
            db = FirebaseFirestore.DefaultInstance;
            initialized = true;
            Debug.Log("Firebase Firestore initialized.");
        }
        else
        {
            Debug.LogError("Firebase dependencies not available: " + dependencyStatus);
        }
    }

    public static async Task SaveOrUpdateNote(SavedNoteData data)
    {
        await Initialize();

        if (!initialized)
        {
            Debug.LogError("Firestore is not initialized.");
            return;
        }

        Dictionary<string, object> noteDictionary = ConvertNoteToDictionary(data);

        await db.Collection("notes").Document(data.noteId).SetAsync(noteDictionary);

        Debug.Log("Cloud note saved: " + data.title);
    }

    public static async Task<List<SavedNoteData>> LoadAllNotes()
    {
        await Initialize();

        List<SavedNoteData> notes = new List<SavedNoteData>();

        if (!initialized)
        {
            Debug.LogError("Firestore is not initialized.");
            return notes;
        }

        QuerySnapshot snapshot = await db.Collection("notes").GetSnapshotAsync();

        foreach (DocumentSnapshot document in snapshot.Documents)
        {
            SavedNoteData note = ConvertDocumentToNote(document);
            notes.Add(note);
        }

        Debug.Log("Cloud notes loaded count: " + notes.Count);
        return notes;
    }

    public static async Task<List<SavedNoteData>> LoadNotesByLocation(string locationLabel)
    {
        await Initialize();

        List<SavedNoteData> notes = new List<SavedNoteData>();

        if (!initialized)
        {
            Debug.LogError("Firestore is not initialized.");
            return notes;
        }

        Query query = db.Collection("notes").WhereEqualTo("locationLabel", locationLabel);
        QuerySnapshot snapshot = await query.GetSnapshotAsync();

        foreach (DocumentSnapshot document in snapshot.Documents)
        {
            SavedNoteData note = ConvertDocumentToNote(document);
            notes.Add(note);
        }

        Debug.Log("Cloud notes for " + locationLabel + ": " + notes.Count);
        return notes;
    }

    public static async Task DeleteNote(string noteId)
    {
        await Initialize();

        if (!initialized)
        {
            Debug.LogError("Firestore is not initialized.");
            return;
        }

        await db.Collection("notes").Document(noteId).DeleteAsync();

        Debug.Log("Cloud note deleted: " + noteId);
    }

    private static Dictionary<string, object> ConvertNoteToDictionary(SavedNoteData data)
    {
        return new Dictionary<string, object>
    {
        { "noteId", data.noteId },
        { "title", data.title },
        { "tasks", data.tasks },
        { "colorHex", data.colorHex },
        { "voiceFilePath", data.voiceFilePath },
        { "voiceDownloadUrl", data.voiceDownloadUrl },
        { "locationLabel", data.locationLabel },
        { "createdDate", data.createdDate },
        { "lastModifiedDate", data.lastModifiedDate },
        { "dueDate", data.dueDate },
        { "dueTime", data.dueTime },
        { "showInDailyCalendar", data.showInDailyCalendar },

        { "positionX", data.position.x },
        { "positionY", data.position.y },
        { "positionZ", data.position.z },

        { "rotationX", data.rotation.x },
        { "rotationY", data.rotation.y },
        { "rotationZ", data.rotation.z },

        { "scaleX", data.scale.x },
        { "scaleY", data.scale.y },
        { "scaleZ", data.scale.z }
    };
    }

    private static SavedNoteData ConvertDocumentToNote(DocumentSnapshot document)
    {
        Dictionary<string, object> dict = document.ToDictionary();

        SavedNoteData note = new SavedNoteData();

        note.noteId = GetString(dict, "noteId");
        note.title = GetString(dict, "title");
        note.tasks = GetString(dict, "tasks");
        note.colorHex = GetString(dict, "colorHex");
        note.voiceFilePath = GetString(dict, "voiceFilePath");
        note.locationLabel = GetString(dict, "locationLabel");
        note.createdDate = GetString(dict, "createdDate");
        note.lastModifiedDate = GetString(dict, "lastModifiedDate");
        note.dueDate = GetString(dict, "dueDate");
        note.dueTime = GetString(dict, "dueTime");
        note.showInDailyCalendar = GetBool(dict, "showInDailyCalendar");
        note.voiceDownloadUrl = GetString(dict, "voiceDownloadUrl");

        note.position = new Vector3(
            GetFloat(dict, "positionX"),
            GetFloat(dict, "positionY"),
            GetFloat(dict, "positionZ")
        );

        note.rotation = new Vector3(
            GetFloat(dict, "rotationX"),
            GetFloat(dict, "rotationY"),
            GetFloat(dict, "rotationZ")
        );

        note.scale = new Vector3(
            GetFloat(dict, "scaleX"),
            GetFloat(dict, "scaleY"),
            GetFloat(dict, "scaleZ")
        );

        return note;
    }

    private static string GetString(Dictionary<string, object> dict, string key)
    {
        if (dict.ContainsKey(key) && dict[key] != null)
        {
            return dict[key].ToString();
        }

        return "";
    }

    private static bool GetBool(Dictionary<string, object> dict, string key)
    {
        if (dict.ContainsKey(key) && dict[key] is bool value)
        {
            return value;
        }

        return false;
    }

    private static float GetFloat(Dictionary<string, object> dict, string key)
    {
        if (!dict.ContainsKey(key) || dict[key] == null)
        {
            return 0f;
        }

        return System.Convert.ToSingle(dict[key]);
    }
}