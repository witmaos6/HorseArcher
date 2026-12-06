using UnityEngine;

[RequireComponent (typeof(Camera))]
public class MainCameraController : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform target;

    [Header("Map Bounds")]
    [SerializeField] Vector2 minBounds;
    [SerializeField] Vector2 maxBounds;

    private Camera cam;
    private float camZ = 0f;

    bool existRB = true;

    private void Awake()
    {
        cam = GetComponent<Camera>();
        camZ = transform.position.z;
    }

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
        if (target == null)
        {
            Debug.LogWarning("target is null");
            return;
        }

        float halfHeight = cam.orthographicSize;
        float halfWidth = halfHeight * cam.aspect;

        float clampedX = Mathf.Clamp(target.position.x, minBounds.x + halfWidth, maxBounds.x - halfWidth);
        float clampedY = Mathf.Clamp(target.position.y, minBounds.y + halfHeight, maxBounds.y - halfHeight);

        transform.position = new Vector3(clampedX, clampedY, transform.position.z);
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;

        Vector3 center = new Vector3((minBounds.x + maxBounds.x) * 0.5f, (minBounds.y + maxBounds.y) * 0.5f, 0f);
        Vector3 size = new Vector3(maxBounds.x - minBounds.x, maxBounds.y - minBounds.y, 0f);

        Gizmos.DrawWireCube(center, size);
    }
}
