using UnityEngine;

[CreateAssetMenu(fileName = "DashCondition", menuName = "Skills/EnemySkillCondition/DashCondition")]
public class DashCondition : EnemySkillCondition
{
    [SerializeField] float validDistance;
    public override bool CanActivate(Transform owner, Transform target)
    {
        if (owner == null || target == null)
        {
            Debug.LogWarning("owenr or target is null");
            return false;
        }

        return Vector3.Distance(owner.position, target.position) >= validDistance;
    }
}