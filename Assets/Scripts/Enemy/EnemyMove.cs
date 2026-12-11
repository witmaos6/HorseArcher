using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
public class EnemyMove : MonoBehaviour
{
    [SerializeField] TransformRequestEvent playerTransformRequest;
    [SerializeField] float moveSpeed = 5.0f;
    [SerializeField] float angleOffset = -90f;

    Rigidbody2D rb;
    Transform player;

    EnemySkillController enemySkillController;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        enemySkillController = GetComponent<EnemySkillController>();
    }

    void Start()
    {
        if(player == null && playerTransformRequest)
        {
            if (!GameEventManager.Raise(playerTransformRequest, out Transform playerTransform))
            {
                Debug.LogWarning("Player Transform Provider가 없습니다.");
            }
            else
            {
                player = playerTransform;
            }
        }
    }

    private void FixedUpdate()
    {
        if(player != null && enemySkillController.EnemyState == EnemyState.Alive)
        {
            // To do: 스킬 시전 중 제어 로직 추가 
            // 현재는 플레이어를 향해서 이동하는 로직만 있지만 수평 이동 로직 추가할 수 있음
            RotateToPlayer();

            MoveToPlayer();
        }
        else
        {
            if (!GameEventManager.Raise(playerTransformRequest, out Transform playerTransform))
            {
                Debug.LogWarning("Player Transform Provider가 없습니다.");
            }
            else
            {
                player = playerTransform;
            }            
        }
    }

    void RotateToPlayer()
    {
        Vector2 direction = (player.position - transform.position).normalized;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle - angleOffset);
    }

    void MoveToPlayer()
    {
        Vector2 direction = (player.position - transform.position).normalized;
        rb.linearVelocity = direction * moveSpeed;
    }
}
