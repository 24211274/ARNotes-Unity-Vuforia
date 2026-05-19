using System.Collections.Generic;
using UnityEngine;
#if UNITY_STANDALONE_WIN || UNITY_WSA
using UnityEngine.Windows.Speech;
#endif

public class ARVoiceCommands : MonoBehaviour
{
    public NoteInteraction targetNote;

    //private KeywordRecognizer keywordRecognizer;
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

      //  keywordRecognizer = new KeywordRecognizer(new List<string>(commands.Keys).ToArray());
      //  keywordRecognizer.OnPhraseRecognized += OnPhraseRecognized;
      //  keywordRecognizer.Start();

        Debug.Log("Voice commands started: edit, delete, color, save");
    }

    //private void OnPhraseRecognized(PhraseRecognizedEventArgs args)
    //{
    //    string command = args.text.ToLower();
    //    Debug.Log("Voice command recognized: " + command);

    //    if (commands.ContainsKey(command))
    //    {
    //        commands[command].Invoke();
    //    }
    //}

    private void EditCommand()
    {
        if (targetNote != null)
        {
            targetNote.EditNote();
        }
    }

    private void DeleteCommand()
    {
        if (targetNote != null)
        {
            targetNote.DeleteNote();
        }
    }

    private void ColorCommand()
    {
        if (targetNote != null)
        {
            targetNote.ChangeColor();
        }
    }

    private void SaveCommand()
    {
        if (targetNote != null)
        {
            targetNote.SaveNote();
        }
    }

    //private void OnDestroy()
    //{
    //    if (keywordRecognizer != null && keywordRecognizer.IsRunning)
    //    {
    //        keywordRecognizer.Stop();
    //        keywordRecognizer.Dispose();
    //    }
    //}
}