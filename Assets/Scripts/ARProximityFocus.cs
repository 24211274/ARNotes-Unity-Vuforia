using UnityEngine;

public class ARProximityFocus : MonoBehaviour
{
    [Header("Camera")]
    public Camera arCamera;

    [Header("Proximity Settings")]
    public float focusDistance = 0.7f;
    public float scaleMultiplier = 1.2f;

    private AR3DButton[] buttons;

    private void Start()
    {
        if (arCamera == null)
        {
            arCamera = Camera.main;
        }

        buttons = FindObjectsByType<AR3DButton>(FindObjectsSortMode.None);
    }

    private void Update()
    {
        if (arCamera == null || buttons == null)
        {
            return;
        }

        foreach (AR3DButton button in buttons)
        {
            if (button == null)
            {
                continue;
            }

            float distance = Vector3.Distance(arCamera.transform.position, button.transform.position);

            if (distance <= focusDistance)
            {
                button.SetFocus(true);
            }
            else
            {
                button.SetFocus(false);
            }
        }
    }
}