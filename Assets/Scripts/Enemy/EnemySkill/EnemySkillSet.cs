using System;
using System.Collections.Generic;
using UnityEngine;

public enum EnemySkillType { Attack, Sensor, Response }

[Serializable]
public class EnemySkillEntry
{
    public SkillEntry skillEntry;
    public float weight = 1f; // EnemySkillType.Attack 에서만 사용
    [SerializeField] EnemySkillCondition condition;

    public bool CanActivate(Transform owner, Transform target, out EnemySkillEntry canSkillEntry) // 파라미터는 EnemyController(스킬 입력 담당 컴포넌트)로 바꿀 수 있음
    {
        canSkillEntry = null;

        if (condition == null || condition.CanActivate(owner, target))
        {
            canSkillEntry = this;
            return true;
        }
        return false;
    }
}

[CreateAssetMenu(fileName = "EnemySkillSet", menuName = "Skills/Enemy Skill Set")]
public class EnemySkillSet : ScriptableObject
{
    [SerializeField] List<EnemySkillEntry> attackSkills = new();
    [SerializeField] List<EnemySkillEntry> sensorSkills = new();
    [SerializeField] List<EnemySkillEntry> responseSkills = new();

    public IReadOnlyList<EnemySkillEntry> Get(EnemySkillType type) => type switch
    {
        EnemySkillType.Attack => attackSkills,
        EnemySkillType.Sensor => sensorSkills,
        EnemySkillType.Response => responseSkills,
        _ => throw new ArgumentOutOfRangeException(nameof(type), type, null),
    };
}