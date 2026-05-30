using System;
using System.Threading.Tasks;
using Firebase;
using Firebase.Storage;
using UnityEngine;

public static class CloudVoiceStorage
{
    private static FirebaseStorage storage;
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
            storage = FirebaseStorage.DefaultInstance;
            initialized = true;
            Debug.Log("Firebase Storage initialized.");
        }
        else
        {
            Debug.LogError("Firebase dependencies not available: " + dependencyStatus);
        }
    }

    public static async Task<string> UploadVoiceNote(string localFilePath, string noteId)
    {
        await Initialize();

        if (!initialized)
        {
            Debug.LogError("Firebase Storage is not initialized.");
            return "";
        }

        if (string.IsNullOrWhiteSpace(localFilePath))
        {
            Debug.LogWarning("Voice upload skipped: local file path is empty.");
            return "";
        }

        if (!System.IO.File.Exists(localFilePath))
        {
            Debug.LogWarning("Voice file does not exist: " + localFilePath);
            return "";
        }

        string storagePath = "voice_notes/" + noteId + "_voice.wav";

        StorageReference voiceRef = storage.RootReference.Child(storagePath);

        await voiceRef.PutFileAsync(localFilePath);

        Uri downloadUri = await voiceRef.GetDownloadUrlAsync();

        string downloadUrl = downloadUri.ToString();

        Debug.Log("Voice note uploaded to Firebase Storage.");
        Debug.Log("Voice download URL: " + downloadUrl);

        return downloadUrl;
    }
}