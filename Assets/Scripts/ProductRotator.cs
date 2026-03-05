using UnityEngine;
using UnityEngine.EventSystems;

public class ProductRotator : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private float rotationSpeed = 0.2f;
    [SerializeField] private Camera mainCamera;

    private bool isDragging = false;

    void Update()
    {
        HandleMouse();
        HandleTouch();
    }

    private void HandleMouse()
    {
        if (Input.GetMouseButtonDown(0))
        {
            if (EventSystem.current.IsPointerOverGameObject())
                return;

            if (IsTouchingObject(Input.mousePosition))
            {
                isDragging = true;
            }
        }

        if (Input.GetMouseButtonUp(0))
        {
            isDragging = false;
        }

        if (isDragging && Input.GetMouseButton(0))
        {
            float rotX = Input.GetAxis("Mouse X") * rotationSpeed * 20f;
            Rotate(rotX);
        }
    }

    private void HandleTouch()
    {
        if (Input.touchCount != 1) return;

        Touch touch = Input.GetTouch(0);

        if (touch.phase == TouchPhase.Began)
        {

            if (EventSystem.current.IsPointerOverGameObject(touch.fingerId))
                return;


            if (IsTouchingObject(touch.position))
            {
                isDragging = true;
            }
        }

        if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
        {
            isDragging = false;
        }

        if (isDragging && touch.phase == TouchPhase.Moved)
        {
            float rotX = touch.deltaPosition.x * rotationSpeed;
            Rotate(rotX);
        }
    }

    private bool IsTouchingObject(Vector2 screenPosition)
    {
        Ray ray = mainCamera.ScreenPointToRay(screenPosition);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit))
        {
           
            if (hit.transform.IsChildOf(transform))
            {
                return true;
            }
        }

        return false;
    }

    private void Rotate(float amount)
    {
        transform.Rotate(transform.up, -amount, Space.Self);
    }
}
