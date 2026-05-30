using UnityEngine;

public class DebugDatabaseControls : MonoBehaviour
{
    public void ClearSavedNotes()
    {
        LocalNoteDatabase.ClearDatabase();
    }
}