using UnityEngine;

public class ARGazeTaskRaycaster : MonoBehaviour
{
    [Header("Camera")]
    public Camera arCamera;

    [Header("Gaze Settings")]
    public float rayDistance = 20f;
    public float dwellTime = 1.2f;

    private ARTaskItem currentTask;
    private float gazeTimer = 0f;
    private bool hasTriggered = false;

    private void Start()
    {
        if (arCamera == null)
        {
            arCamera = Camera.main;
        }
    }

    private void Update()
    {
        CastCenterRay();
    }

    private void CastCenterRay()
    {
        if (arCamera == null)
        {
            return;
        }

        Vector2 centerScreen = new Vector2(Screen.width / 2f, Screen.height / 2f);
        Ray ray = arCamera.ScreenPointToRay(centerScreen);

        if (Physics.Raycast(ray, out RaycastHit hit, rayDistance))
        {
            ARTaskItem taskItem = hit.collider.GetComponentInParent<ARTaskItem>();

            if (taskItem != null)
            {
                HandleGazeOnTask(taskItem);
                return;
            }
        }

        ResetGaze();
    }

    private void HandleGazeOnTask(ARTaskItem taskItem)
    {
        if (currentTask != taskItem)
        {
            ResetGaze();

            currentTask = taskItem;
            currentTask.SetFocus(true);
        }

        gazeTimer += Time.deltaTime;

        if (!hasTriggered && gazeTimer >= dwellTime)
        {
            currentTask.ToggleChecked();
            hasTriggered = true;

            NoteInteraction note = currentTask.GetComponentInParent<NoteInteraction>();

            if (note != null)
            {
                note.SaveNote();
            }

            Debug.Log("Gaze check/uncheck triggered.");
        }
    }

    private void ResetGaze()
    {
        if (currentTask != null)
        {
            currentTask.SetFocus(false);
        }

        currentTask = null;
        gazeTimer = 0f;
        hasTriggered = false;
    }
}