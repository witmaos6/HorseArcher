using System;
using UnityEngine;

[Serializable]
public class SkillEntry
{
    [SerializeField] private SkillID skillID;
    [SerializeField] private SkillDefinition definition;
    [SerializeField] private SkillExecutor executor;

    public SkillID SkillID => skillID;
    public SkillDefinition Definition => definition;
    public SkillExecutor Executor => executor;
}