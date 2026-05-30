using UnityEngine;

public class HandWaveReloadGesture : MonoBehaviour
{
    [Header("References")]
    public SmartReloadManager smartReloadManager;

    [Header("Gesture Settings")]
    public float gestureCooldown = 1.0f;
    public float horizontalThreshold = 120f;
    public float maxGestureTime = 0.8f;

    private Vector2 startPosition;
    private float startTime;
    private bool isTracking = false;
    private float lastGestureTime = -10f;

    private void Update()
    {
        if (smartReloadManager == null)
        {
            return;
        }

        if (!smartReloadManager.IsReloadPanelOpen())
        {
            return;
        }

        DetectMouseGestureInEditor();
        DetectTouchGestureOnMobile();
    }

    private void DetectMouseGestureInEditor()
    {
#if UNITY_EDITOR
        if (Input.GetMouseButtonDown(0))
        {
            BeginGesture(Input.mousePosition);
        }

        if (Input.GetMouseButtonUp(0) && isTracking)
        {
            EndGesture(Input.mousePosition);
        }
#endif
    }

    private void DetectTouchGestureOnMobile()
    {
        if (Input.touchCount == 0)
        {
            return;
        }

        Touch touch = Input.GetTouch(0);

        if (touch.phase == TouchPhase.Began)
        {
            BeginGesture(touch.position);
        }
        else if (touch.phase == TouchPhase.Ended && isTracking)
        {
            EndGesture(touch.position);
        }
    }

    private void BeginGesture(Vector2 position)
    {
        if (Time.time - lastGestureTime < gestureCooldown)
        {
            return;
        }

        startPosition = position;
        startTime = Time.time;
        isTracking = true;
    }

    private void EndGesture(Vector2 endPosition)
    {
        isTracking = false;

        float gestureTime = Time.time - startTime;

        if (gestureTime > maxGestureTime)
        {
            return;
        }

        Vector2 delta = endPosition - startPosition;

        if (Mathf.Abs(delta.x) < horizontalThreshold)
        {
            return;
        }

        if (Mathf.Abs(delta.x) < Mathf.Abs(delta.y))
        {
            return;
        }

        lastGestureTime = Time.time;

        if (delta.x > 0)
        {
            Debug.Log("Hand/Swipe gesture detected: RIGHT");
            smartReloadManager.ShowNext();
        }
        else
        {
            Debug.Log("Hand/Swipe gesture detected: LEFT");
            smartReloadManager.ShowPrevious();
        }
    }
}