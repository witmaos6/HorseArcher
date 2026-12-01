using UnityEngine;

[RequireComponent (typeof(Camera))]
public class MainCameraController : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform target;

    bool existRB = true;

    private void Start()
    {
        if(target != null)
        {
            Rigidbody2D rigidbody2D = target.GetComponent<Rigidbody2D>();
            if(rigidbody2D == null)
            {
                existRB = false;
            }
        }
    }

    private void LateUpdate()
    {
        if(!existRB)
        {
            Move();
        }
    }

    private void FixedUpdate()
    {
        if (existRB)
        {
            Move();
        }
    }

    void Move()
    {
        // To do: 이동 제한 추가 필요
        Vector3 targetPosition = target.position;
        targetPosition.z = transform.position.z;
        transform.position = targetPosition;
    }
}
