using UnityEngine;

// 임시 코드
public abstract class EnemySkillCondition : ScriptableObject
{
    public abstract bool IsMet(Transform owner);
}

//public class DashCondition : EnemySkillCondition          // 거리 N 이상
//{
//    [SerializeField] float minDistance;
//    public override bool IsMet(EnemyController o) => o.DistanceToTarget >= minDistance;
//}

//public class MeleeAttackCondition : EnemySkillCondition   // 거리 N 이하 + 각도 M 이내
//{
//    [SerializeField] float maxDistance, halfAngle;
//    public override bool IsMet(EnemyController o) => o.DistanceToTarget <= maxDistance && o.AngleToTarget <= halfAngle;
//}
