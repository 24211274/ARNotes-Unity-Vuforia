using UnityEngine;
using UnityEngine.UI;

public class ReloadCardDwellSelector : MonoBehaviour
{
    [Header("References")]
    public SmartReloadManager smartReloadManager;

    [Header("Dwell Settings")]
    public float dwellTime = 1.5f;
    public Text dwellStatusText;

    private float dwellTimer = 0f;
    private bool isDwelling = false;

    private void Update()
    {
        if (smartReloadManager == null || !smartReloadManager.IsReloadPanelOpen())
        {
            ResetDwell();
            return;
        }

        // Prototype gaze/dwell:
        // In Editor: hold Space to simulate gaze on the selected card.
        // On mobile: long press anywhere on the ReloadPanel confirms the selected card.
#if UNITY_EDITOR
        if (Input.GetKey(KeyCode.Space))
        {
            ContinueDwell();
        }
        else
        {
            ResetDwell();
        }
#else
        if (Input.touchCount > 0)
        {
            ContinueDwell();
        }
        else
        {
            ResetDwell();
        }
#endif
    }

    private void ContinueDwell()
    {
        isDwelling = true;
        dwellTimer += Time.deltaTime;

        if (dwellStatusText != null)
        {
            float remaining = Mathf.Max(0f, dwellTime - dwellTimer);
            dwellStatusText.text = "Loading selected note in " + remaining.ToString("0.0") + "s";
        }

        if (dwellTimer >= dwellTime)
        {
            smartReloadManager.LoadSelectedNote();
            ResetDwell();
        }
    }

    private void ResetDwell()
    {
        if (!isDwelling && dwellTimer <= 0f)
        {
            return;
        }

        isDwelling = false;
        dwellTimer = 0f;

        if (dwellStatusText != null)
        {
            dwellStatusText.text = "Wave hand left/right to browse • Hold gaze to load";
        }
    }
}