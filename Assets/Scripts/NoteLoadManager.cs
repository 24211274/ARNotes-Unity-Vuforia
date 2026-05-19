using UnityEngine;

public class NoteLoadManager : MonoBehaviour
{
    [Header("Prefab")]
    public GameObject notePrefab;

    [Header("Parent")]
    public Transform notesParent;

    [Header("Settings")]
    public bool loadOnStart = true;

    private void Start()
    {
        if (loadOnStart)
        {
            LoadSavedNotes();
        }

        Debug.Log("path:" + Application.persistentDataPath);

    }

    public void LoadSavedNotes()
    {
        if (notePrefab == null)
        {
            Debug.LogWarning("NoteLoadManager: Note Prefab is not assigned.");
            return;
        }

        if (notesParent == null)
        {
            Debug.LogWarning("NoteLoadManager: Notes Parent is not assigned.");
            return;
        }

        SavedNoteList database = LocalNoteDatabase.LoadDatabase();

        if (database == null || database.notes == null || database.notes.Count == 0)
        {
            Debug.Log("No saved notes found.");
            return;
        }

        Debug.Log("Loading saved notes count: " + database.notes.Count);

        foreach (SavedNoteData noteData in database.notes)
        {
            GameObject noteObject = Instantiate(notePrefab, notesParent);

            NoteInteraction noteInteraction = noteObject.GetComponent<NoteInteraction>();

            if (noteInteraction != null)
            {
                noteInteraction.ApplyLoadedData(noteData);
            }
            else
            {
                Debug.LogWarning("Loaded note prefab does not have NoteInteraction.");
            }
        }
    }
}