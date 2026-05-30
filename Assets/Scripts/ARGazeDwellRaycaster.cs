using UnityEngine;
using UnityEngine.UI;

public class ARGazeDwellRaycaster : MonoBehaviour
{
    [Header("Camera")]
    public Camera arCamera;
    public float rayDistance = 20f;

    [Header("Dwell Settings")]
    public float dwellTime = 1.5f;
    public Image dwellProgressImage;

    private AR3DButton currentButton;
    private float gazeTimer = 0f;

    private void Start()
    {
        if (arCamera == null)
        {
            arCamera = Camera.main;
        }

        if (dwellProgressImage != null)
        {
            dwellProgressImage.fillAmount = 0f;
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
            AR3DButton hitButton = hit.collider.GetComponent<AR3DButton>();

            if (hitButton != null)
            {
                HandleGazeOnButton(hitButton);
                return;
            }
        }

        ResetGaze();
    }

    private void HandleGazeOnButton(AR3DButton button)
    {
        if (currentButton != button)
        {
            ResetGaze();
            currentButton = button;
            currentButton.SetFocus(true);
        }

        gazeTimer += Time.deltaTime;

        if (dwellProgressImage != null)
        {
            dwellProgressImage.fillAmount = gazeTimer / dwellTime;
        }

        if (gazeTimer >= dwellTime)
        {
            currentButton.Press();
            ResetGaze();
        }
    }

    private void ResetGaze()
    {
        if (currentButton != null)
        {
            currentButton.SetFocus(false);
        }

        currentButton = null;
        gazeTimer = 0f;

        if (dwellProgressImage != null)
        {
            dwellProgressImage.fillAmount = 0f;
        }
    }
}