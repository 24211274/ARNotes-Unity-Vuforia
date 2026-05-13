using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SmartReloadManager : MonoBehaviour
{
    [Header("3D Card")]
    public SavedNoteCard3D savedNoteCard3D;
    [Header("UI")]
    public GameObject reloadPanel;
    public Text cardTitleText;
    public Text cardDetailsText;
    public Text instructionText;

    [Header("Note Loading")]
    public GameObject notePrefab;
    public Transform notesParent;
    private bool isReloadModeActive = false;
    private List<SavedNoteData> filteredNotes = new List<SavedNoteData>();
    private int currentIndex = 0;
    private string currentLocationFilter = "Other";

    public void OpenReloadPanel()
    {
        isReloadModeActive = true;

        if (reloadPanel != null)
        {
            reloadPanel.SetActive(true);
        }

        instructionText.text = "Choose a location to view saved notes";
        cardTitleText.text = "No note selected";
        cardDetailsText.text = "Select a location first";
    }

    public void CloseReloadPanel()
    {
        isReloadModeActive = false;

        if (reloadPanel != null)
        {
            reloadPanel.SetActive(false);
        }

        if (savedNoteCard3D != null)
        {
            savedNoteCard3D.HideCard();
        }
    }

    public void FilterDesk()
    {
        FilterByLocation("Desk");
    }

    public void FilterKitchen()
    {
        FilterByLocation("Kitchen");
    }

    public void FilterDoor()
    {
        FilterByLocation("Door");
    }

    public void FilterComputer()
    {
        FilterByLocation("Computer");
    }

    public void FilterOther()
    {
        FilterByLocation("Other");
    }

    private void FilterByLocation(string location)
    {
        currentLocationFilter = location;
        filteredNotes.Clear();

        SavedNoteList database = LocalNoteDatabase.LoadDatabase();

        if (database == null || database.notes == null)
        {
            ShowNoNotes(location);
            return;
        }

        foreach (SavedNoteData note in database.notes)
        {
            string noteLocation = note.locationLabel;

            if (string.IsNullOrEmpty(noteLocation))
            {
                noteLocation = "Other";
            }

            if (noteLocation == location)
            {
                filteredNotes.Add(note);
            }
        }

        currentIndex = 0;

        if (filteredNotes.Count == 0)
        {
            ShowNoNotes(location);
        }
        else
        {
            UpdateCard();
        }
        if (filteredNotes.Count > 0 && reloadPanel != null)
        {
            reloadPanel.SetActive(false);
        }
    }

    private void ShowNoNotes(string location)
    {
        instructionText.text = "Location: " + location;
        cardTitleText.text = "No saved notes";
        cardDetailsText.text = "There are no saved notes for " + location;
        if (FeedbackManager.Instance != null)
        {
            FeedbackManager.Instance.PlayError("No notes found for " + location);
        }
        if (savedNoteCard3D != null)
        {
            savedNoteCard3D.ShowCard(
                "No saved notes",
                "There are no saved notes for " + location
            );
        }
    }

    private void UpdateCard()
    {
        if (filteredNotes.Count == 0)
        {
            return;
        }
        if (reloadPanel != null)
        {
            reloadPanel.SetActive(false);
        }
        SavedNoteData note = filteredNotes[currentIndex];

        int taskCount = CountTasks(note.tasks);
        bool hasVoice = !string.IsNullOrEmpty(note.voiceFilePath);

        instructionText.text = "Location: " + currentLocationFilter +
                               "  (" + (currentIndex + 1) + "/" + filteredNotes.Count + ")";

        cardTitleText.text = note.title;

        string details =
            taskCount + " tasks\n" +
            "Voice note: " + (hasVoice ? "Yes" : "No") + "\n" +
            "Last modified: " + note.lastModifiedDate;

        cardDetailsText.text = details;

        if (savedNoteCard3D != null)
        {
            savedNoteCard3D.ShowCard(note.title, details);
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

    public void ShowNext()
    {
        if (filteredNotes.Count == 0)
        {
            return;
        }

        currentIndex++;

        if (currentIndex >= filteredNotes.Count)
        {
            currentIndex = 0;
        }

        UpdateCard();
        if (FeedbackManager.Instance != null)
        {
            FeedbackManager.Instance.ShowStatus("Next saved note");
        }
        Debug.Log("Smart Reload: next note selected.");
    }

    public void ShowPrevious()
    {
        if (filteredNotes.Count == 0)
        {
            return;
        }

        currentIndex--;

        if (currentIndex < 0)
        {
            currentIndex = filteredNotes.Count - 1;
        }
        if (FeedbackManager.Instance != null)
        {
            FeedbackManager.Instance.ShowStatus("Previous saved note");
        }
        UpdateCard();
        Debug.Log("Smart Reload: previous note selected.");
    }
    public bool IsReloadPanelOpen()
    {
        return isReloadModeActive;
    }
    private Vector3 GetReloadSpawnPosition()
    {
        float spacing = 0.12f;
        int count = notesParent.childCount;

        float xOffset = (count % 3 - 1) * spacing;
        float zOffset = 0.08f + (count / 3) * spacing;

        return new Vector3(xOffset, 0f, zOffset);
    }
    public void LoadSelectedNote()
    {
        if (filteredNotes.Count == 0)
        {
            Debug.LogWarning("No selected note to load.");
            return;
        }
       
        if (notePrefab == null || notesParent == null)
        {
            Debug.LogWarning("NotePrefab or NotesParent is not assigned.");
            return;
        }

        SavedNoteData selectedNote = filteredNotes[currentIndex];

        GameObject noteObject = Instantiate(notePrefab, notesParent);

        NoteInteraction noteInteraction = noteObject.GetComponent<NoteInteraction>();
        if (FeedbackManager.Instance != null)
        {
            FeedbackManager.Instance.PlaySuccess("Loaded note: " + selectedNote.title);
        }
        if (noteInteraction != null)
        {
            noteInteraction.ApplyLoadedData(selectedNote);

            noteObject.transform.localPosition = GetReloadSpawnPosition();
            noteObject.transform.localRotation = Quaternion.identity;

            Debug.Log("Loaded selected note: " + selectedNote.title);
        }

        CloseReloadPanel();
    }
}