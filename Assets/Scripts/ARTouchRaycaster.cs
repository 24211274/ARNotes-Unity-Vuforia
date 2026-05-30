using UnityEngine;
using UnityEngine.EventSystems;

public class ARTouchRaycaster : MonoBehaviour
{
    public Camera arCamera;
    public float rayDistance = 20f;

    private void Start()
    {
        if (arCamera == null)
        {
            arCamera = Camera.main;
        }
    }

    private void Update()
    {
        HandleTouchInput();

#if UNITY_EDITOR
        HandleMouseInput();
#endif
    }

    private void HandleTouchInput()
    {
        if (Input.touchCount == 0)
        {
            return;
        }

        Touch touch = Input.GetTouch(0);

        if (touch.phase != TouchPhase.Began)
        {
            return;
        }

        // يمنع التعارض إذا المستخدم ضغط على UI Button عادي
        if (EventSystem.current != null &&
            EventSystem.current.IsPointerOverGameObject(touch.fingerId))
        {
            Debug.Log("Touch is over UI, physics raycast ignored.");
            return;
        }

        CastRay(touch.position);
    }

    private void HandleMouseInput()
    {
        if (!Input.GetMouseButtonDown(0))
        {
            return;
        }

        if (EventSystem.current != null &&
            EventSystem.current.IsPointerOverGameObject())
        {
            Debug.Log("Mouse is over UI, physics raycast ignored.");
            return;
        }

        CastRay(Input.mousePosition);
    }

    private void CastRay(Vector2 screenPosition)
    {
        if (arCamera == null)
        {
            Debug.LogWarning("AR Camera is not assigned.");
            return;
        }

        Ray ray = arCamera.ScreenPointToRay(screenPosition);

        if (Physics.Raycast(ray, out RaycastHit hit, rayDistance))
        {
            Debug.Log("Physics Ray hit: " + hit.collider.gameObject.name);

            AR3DButton button = hit.collider.GetComponent<AR3DButton>();

            if (button != null)
            {
                button.Press();
            }
        }
        else
        {
            Debug.Log("Physics Ray hit nothing.");
        }
    }
}