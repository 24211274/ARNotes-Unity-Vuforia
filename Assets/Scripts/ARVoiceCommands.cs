using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Windows.Speech;

public class ARVoiceCommands : MonoBehaviour
{
    public NoteInteraction targetNote;

    private KeywordRecognizer keywordRecognizer;
    private Dictionary<string, System.Action> commands;

    private void Start()
    {
        commands = new Dictionary<string, System.Action>
        {
            { "edit", EditCommand },
            { "delete", DeleteCommand },
            { "color", ColorCommand },
            { "save", SaveCommand }
        };

        keywordRecognizer = new KeywordRecognizer(new List<string>(commands.Keys).ToArray());
        keywordRecognizer.OnPhraseRecognized += OnPhraseRecognized;
        keywordRecognizer.Start();

        Debug.Log("Voice commands started: edit, delete, color, save");
    }

    private void OnPhraseRecognized(PhraseRecognizedEventArgs args)
    {
        string command = args.text.ToLower();
        Debug.Log("Voice command recognized: " + command);

        if (commands.ContainsKey(command))
        {
            commands[command].Invoke();
        }
    }

    private NoteInteraction GetActiveNote()
    {
        // If the assigned target note exists and is active, use it.
        if (targetNote != null && targetNote.gameObject.activeInHierarchy)
        {
            return targetNote;
        }

        // Otherwise, find the active note currently placed in the scene.
        NoteInteraction activeNote = FindObjectOfType<NoteInteraction>();

        if (activeNote == null)
        {
            Debug.LogWarning("No active NoteInteraction found for voice command.");
        }

        return activeNote;
    }

    private void EditCommand()
    {
        NoteInteraction note = GetActiveNote();

        if (note != null)
        {
            Debug.Log("Voice command executing: Edit");
            note.EditNote();
        }
    }

    private void DeleteCommand()
    {
        NoteInteraction note = GetActiveNote();

        if (note != null)
        {
            Debug.Log("Voice command executing: Delete");
            note.DeleteNote();
        }
    }

    private void ColorCommand()
    {
        NoteInteraction note = GetActiveNote();

        if (note != null)
        {
            Debug.Log("Voice command executing: Color");
            note.ChangeColor();
        }
    }

    private void SaveCommand()
    {
        NoteInteraction note = GetActiveNote();

        if (note != null)
        {
            Debug.Log("Voice command executing: Save");
            note.SaveNote();
        }
    }

    private void OnDestroy()
    {
        if (keywordRecognizer != null)
        {
            keywordRecognizer.OnPhraseRecognized -= OnPhraseRecognized;

            if (keywordRecognizer.IsRunning)
            {
                keywordRecognizer.Stop();
            }

            keywordRecognizer.Dispose();
        }
    }
}