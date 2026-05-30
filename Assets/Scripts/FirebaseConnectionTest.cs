using Firebase;
using Firebase.Firestore;
using UnityEngine;

public class FirebaseConnectionTest : MonoBehaviour
{
    private async void Start()
    {
        Debug.Log("Checking Firebase dependencies...");

        DependencyStatus status = await FirebaseApp.CheckAndFixDependenciesAsync();

        if (status == DependencyStatus.Available)
        {
            Debug.Log("Firebase is ready.");

            FirebaseFirestore db = FirebaseFirestore.DefaultInstance;

            await db.Collection("test").Document("connection").SetAsync(
                new System.Collections.Generic.Dictionary<string, object>
                {
                    { "message", "Unity connected to Firebase" },
                    { "time", System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") }
                }
            );

            Debug.Log("Test document written to Firestore.");
        }
        else
        {
            Debug.LogError("Firebase dependencies are not available: " + status);
        }
    }
}