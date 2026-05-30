using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;


[Serializable]
public class SavedNoteList
{
    public List<SavedNoteData> notes = new List<SavedNoteData>();
}

public static class LocalNoteDatabase
{
    private static string FilePath
    {
        get
        {
            return Path.Combine(Application.persistentDataPath, "notes_database.json");
        }
    }
    public static SavedNoteData GetNoteById(string noteId)
    {
        SavedNoteList database = LoadDatabase();

        if (database == null || database.notes == null)
        {
            return null;
        }

        return database.notes.Find(note => note.noteId == noteId);
    }

    public static void SaveOrUpdateNote(SavedNoteData noteData)
    {
        SavedNoteList database = LoadDatabase();

        int existingIndex = database.notes.FindIndex(note => note.noteId == noteData.noteId);

        if (existingIndex >= 0)
        {
            database.notes[existingIndex] = noteData;
        }
        else
        {
            database.notes.Add(noteData);
        }

        string json = JsonUtility.ToJson(database, true);
        File.WriteAllText(FilePath, json);

        Debug.Log("Note saved successfully.");
        Debug.Log("Database path: " + FilePath);
        Debug.Log(json);
    }

    public static void ClearDatabase()
    {
        SavedNoteList emptyDatabase = new SavedNoteList();

        string json = JsonUtility.ToJson(emptyDatabase, true);
        File.WriteAllText(FilePath, json);

        Debug.Log("Local note database cleared.");
    }

    public static SavedNoteList LoadDatabase()
    {
        if (!File.Exists(FilePath))
        {
            return new SavedNoteList();
        }

        string json = File.ReadAllText(FilePath);

        if (string.IsNullOrWhiteSpace(json))
        {
            return new SavedNoteList();
        }

        return JsonUtility.FromJson<SavedNoteList>(json);
    }

    public static void DeleteNote(string noteId)
    {
        SavedNoteList database = LoadDatabase();

        database.notes.RemoveAll(note => note.noteId == noteId);

        string json = JsonUtility.ToJson(database, true);
        File.WriteAllText(FilePath, json);

        Debug.Log("Note deleted from local database: " + noteId);
    }
}