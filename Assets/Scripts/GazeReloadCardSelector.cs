using UnityEngine;

public class GazeReloadCardSelector : MonoBehaviour
{
    [Header("References")]
    public Camera arCamera;
    public SmartReloadManager smartReloadManager;

    [Header("Gaze Settings")]
    public float rayDistance = 20f;
    public float dwellTime = 1.5f;

    private SavedNoteCard3D currentCard;
    private float dwellTimer = 0f;
    private bool hasLoaded = false;

    private void Start()
    {
        if (arCamera == null)
        {
            arCamera = Camera.main;
        }
    }

    private void Update()
    {
        if (smartReloadManager == null || !smartReloadManager.IsReloadPanelOpen())
        {
            ResetGaze();
            return;
        }

        CastCenterRay();
    }

    private void CastCenterRay()
    {
        if (arCamera == null)
        {
            return;
        }

        Vector2 center = new Vector2(Screen.width / 2f, Screen.height / 2f);
        Ray ray = arCamera.ScreenPointToRay(center);

        if (Physics.Raycast(ray, out RaycastHit hit, rayDistance))
        {
            SavedNoteCard3D card = hit.collider.GetComponent<SavedNoteCard3D>();

            if (card == null)
            {
                card = hit.collider.GetComponentInParent<SavedNoteCard3D>();
            }

            if (card != null && card.gameObject.activeInHierarchy)
            {
                HandleGazeOnCard(card);
                return;
            }
        }

        ResetGaze();
    }

    private void HandleGazeOnCard(SavedNoteCard3D card)
    {
        if (currentCard != card)
        {
            ResetGaze();
            currentCard = card;
        }

        dwellTimer += Time.deltaTime;

        float progress = Mathf.Clamp01(dwellTimer / dwellTime);
        currentCard.SetFocus(true, progress);

        if (!hasLoaded && dwellTimer >= dwellTime)
        {
            hasLoaded = true;

            Debug.Log("Gaze/Dwell selected saved note card.");
            if (FeedbackManager.Instance != null)
            {
                FeedbackManager.Instance.PlaySuccess("Selected saved note");
            }
            smartReloadManager.LoadSelectedNote();

            ResetGaze();
        }
    }

    private void ResetGaze()
    {
        if (currentCard != null)
        {
            currentCard.SetFocus(false, 0f);
        }

        currentCard = null;
        dwellTimer = 0f;
        hasLoaded = false;
    }
}