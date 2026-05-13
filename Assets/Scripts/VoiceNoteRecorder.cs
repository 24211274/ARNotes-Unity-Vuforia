using System.IO;
using UnityEngine;
using UnityEngine.UI;

public class VoiceNoteRecorder : MonoBehaviour
{
    [Header("Audio")]
    public AudioSource audioSource;

    [Header("UI")]
    public Text voiceButtonText;

    [Header("Settings")]
    public int maxRecordSeconds = 15;
    public int sampleRate = 44100;

    private AudioClip recordedClip;
    private string microphoneDevice;
    private bool isRecording = false;

    private string savedVoicePath;

    private NoteInteraction noteInteraction;

    private void Awake()
    {
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }

        noteInteraction = GetComponent<NoteInteraction>();
    }

    public void ToggleRecording()
    {
        if (isRecording)
        {
            StopRecording();
        }
        else
        {
            StartRecording();
        }
    }

    private void StartRecording()
    {
        if (Microphone.devices.Length == 0)
        {
            Debug.LogWarning("No microphone device found.");
            return;
        }
        if (FeedbackManager.Instance != null)
        {
            FeedbackManager.Instance.PlaySuccess("Recording started");
        }

        microphoneDevice = Microphone.devices[0];

        recordedClip = Microphone.Start(
            microphoneDevice,
            false,
            maxRecordSeconds,
            sampleRate
        );

        isRecording = true;

        if (voiceButtonText != null)
        {
            voiceButtonText.text = "⏹ Stop";
        }

        Debug.Log("Voice note recording started.");
    }

    private void StopRecording()
    {
        if (!isRecording)
        {
            return;
        }

        Microphone.End(microphoneDevice);
        isRecording = false;

        if (audioSource != null)
        {
            audioSource.clip = recordedClip;
        }

        SaveRecordedClipAsWav();

        if (voiceButtonText != null)
        {
            voiceButtonText.text = " ● Rec🎙";
        }

        Debug.Log("Voice note recording stopped, saved as WAV, and attached to note.");
    }

    private void SaveRecordedClipAsWav()
    {
        if (recordedClip == null)
        {
            Debug.LogWarning("No recorded clip to save.");
            return;
        }

        string noteId = "voice_note";

        if (noteInteraction != null && !string.IsNullOrEmpty(noteInteraction.noteId))
        {
            noteId = noteInteraction.noteId;
        }

        string folderPath = Path.Combine(Application.persistentDataPath, "VoiceNotes");
        string fileName = noteId + "_voice.wav";
        savedVoicePath = Path.Combine(folderPath, fileName);

        WavUtility.SaveAudioClipToWav(recordedClip, savedVoicePath);

        if (noteInteraction != null)
        {
            noteInteraction.voiceFilePath = savedVoicePath;
            noteInteraction.SaveNote();
        }

        Debug.Log("Voice note file path: " + savedVoicePath);
    }

    public void PlayVoiceNote()
    {
        if (FeedbackManager.Instance != null)
        {
            FeedbackManager.Instance.ShowStatus("Playing voice note");
        }
        if (FeedbackManager.Instance != null)
        {
            FeedbackManager.Instance.PlayError("No voice note recorded");
        }
        if (audioSource == null)
        {
            Debug.LogWarning("AudioSource is missing.");
            return;
        }

        if (audioSource.clip != null)
        {
            audioSource.Play();
            Debug.Log("Playing voice note from memory.");
            return;
        }

        if (!string.IsNullOrEmpty(savedVoicePath))
        {
            AudioClip loadedClip = WavUtility.LoadWavFromFile(savedVoicePath);

            if (loadedClip != null)
            {
                audioSource.clip = loadedClip;
                audioSource.Play();
                Debug.Log("Playing voice note from WAV file.");
            }

            return;
        }

        Debug.LogWarning("No voice note recorded or loaded yet.");
    }

    public void LoadVoiceNote(string filePath)
    {
        savedVoicePath = filePath;

        if (string.IsNullOrEmpty(savedVoicePath))
        {
            return;
        }

        AudioClip loadedClip = WavUtility.LoadWavFromFile(savedVoicePath);

        if (loadedClip != null && audioSource != null)
        {
            audioSource.clip = loadedClip;
            Debug.Log("Voice note loaded from file: " + savedVoicePath);
        }
    }
}