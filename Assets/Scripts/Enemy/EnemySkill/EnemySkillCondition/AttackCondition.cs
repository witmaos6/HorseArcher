using UnityEngine;

[CreateAssetMenu(fileName = "AttackCondition", menuName = "Skills/EnemySkillCondition/AttackCondition")]
public class AttackCondition : EnemySkillCondition
{
    [SerializeField] float validDistance;
    [Tooltip("정면 기준 한쪽 허용 각도 (예: 45 입력 시 총 90도 범위)")]
    [SerializeField][Range(0f, 180f)] float validAngle = 180f;
    public override bool CanActivate(Transform owner, Transform target)
    {
        if (owner == null || target == null)
        {
            Debug.LogWarning("owner or target is null");
            return false;
        }

        Vector2 ownerPosition = owner.position;
        Vector2 targetPosition = target.position;
        Vector2 directionToTarget = targetPosition - ownerPosition;
        float sqrDistance = directionToTarget.sqrMagnitude;

        if (sqrDistance > validDistance * validDistance)
            return false;

        if (sqrDistance <= Mathf.Epsilon)
            return true;

        Vector2 normalizedDirection = directionToTarget / Mathf.Sqrt(sqrDistance);
        Vector2 forwardDirection = -owner.up; // 현재는 정면이 -up이지만 추후에 변경할 수 있음

        Debug.DrawRay(owner.position, (Vector3)forwardDirection * 2f, Color.green);        // 코드가 쓰는 정면
        Debug.DrawRay(owner.position, (Vector3)normalizedDirection * 2f, Color.yellow);

        float dotProduct = Vector2.Dot(forwardDirection, normalizedDirection);
        float cosineThreshold = Mathf.Cos(validAngle * Mathf.Deg2Rad);

        return dotProduct >= cosineThreshold;
    }
}