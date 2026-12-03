using UnityEngine;
using UnityEngine.InputSystem;

public class ArrowPointer : MonoBehaviour
{
    private Camera cam;

    [SerializeField] Transform parent;
    [SerializeField] float angleOffset = 0f;

    private void Start()
    {
        cam = Camera.main;
        
    }

    void LateUpdate()
    {
        Move();

        // To do: 게이지 기능 구현
    }

    void Move()
    {
        if (Mouse.current != null && cam != null)
        {
            Vector3 mouseScreenPos = Mouse.current.position.ReadValue();

            float distanceFromCamera = Mathf.Abs(cam.transform.position.z);
            mouseScreenPos.z = distanceFromCamera;

            Vector3 mouseWorldPos = cam.ScreenToWorldPoint(mouseScreenPos);
            mouseWorldPos.z = 0f;
            transform.localPosition = transform.parent.InverseTransformPoint(mouseWorldPos);

            Vector3 direction = transform.position - parent.position;
            if(direction.sqrMagnitude > 0f)
            {
                float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
                transform.rotation = Quaternion.Euler(0f, 0f, angle + angleOffset);
            }
        }
        else
        {
            cam = Camera.main;
        }
    }
}
