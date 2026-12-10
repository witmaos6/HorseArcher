using UnityEngine;

public abstract class EnemySkillCondition : ScriptableObject
{
    public abstract bool CanActivate(Transform owner, Transform target);
}
