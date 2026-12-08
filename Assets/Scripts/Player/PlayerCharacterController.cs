using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
public class PlayerCharacterController : MonoBehaviour
{
    enum State
    {
        Alive = 0,
        Dead = 1,
    }
    [Header("Movement Settings")]
    [SerializeField] float moveSpeed = 5.0f;
    [SerializeField] float acceleration = 10f;
    [SerializeField] float rotationAngularSpeed = 360f;
    private Vector2 lastMoveDir = Vector2.up;
    private float currentSpeed = 0f;

    State state = State.Alive;

    InputSystem_Actions controls;

    Rigidbody2D rb;

    private void OnEnable()
    {
        controls.Enable();
    }

    private void OnDisable()
    {
        controls.Disable();
    }

    private void Awake()
    {
        controls = new InputSystem_Actions();
        rb = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        
    }

    void Update()
    {
        if(state == State.Alive)
        {
            CalculateMovementLogic();
        }
    }

    void CalculateMovementLogic()
    {
        Vector2 inputVec = controls.Player.Move.ReadValue<Vector2>();

        if (inputVec.sqrMagnitude > 0)
        {
            Vector2 targetDir = inputVec.normalized;
            float angleDiff = Vector2.Angle(lastMoveDir.normalized, targetDir);

            float penalty = TurningPanelty(angleDiff);
            float penelizedSpeed = moveSpeed * penalty;
            if (currentSpeed > penelizedSpeed)
            {
                currentSpeed = penelizedSpeed;
            }

            float targetAngle = Mathf.Atan2(targetDir.y, targetDir.x) * Mathf.Rad2Deg - 90f;
            Quaternion targetRotation = Quaternion.Euler(0f, 0f, targetAngle);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, rotationAngularSpeed * Time.deltaTime);

            Vector3 up = transform.up;
            lastMoveDir = new Vector2(up.x, up.y).normalized;
        }

        currentSpeed = Mathf.MoveTowards(currentSpeed, moveSpeed, acceleration * Time.deltaTime);
    }

    float TurningPanelty(float angleDiff)
    {
        if (angleDiff <= 10f)
        {
            return 1f;
        }
        else if (angleDiff <= 90f)
        {
            float t = (angleDiff - 10f) / (90f - 10f);
            return Mathf.Lerp(1.0f, 0.5f, t);
        }
        float temp = (angleDiff - 90f) / (180f - 90f);
        return Mathf.Lerp(0.5f, 0.1f, temp);
    }

    private void FixedUpdate()
    {
        Move();
    }

    void Move()
    {
        if (state == State.Dead)
        {
            rb.linearVelocity = Vector3.zero;
            return;
        }
        rb.linearVelocity = lastMoveDir.normalized * currentSpeed;
    }
}
