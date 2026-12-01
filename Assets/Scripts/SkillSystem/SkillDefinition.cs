using UnityEngine;

public abstract class SkillDefinition : ScriptableObject
{
    [Header("Common Skill Data")]
    [SerializeField, Min(0f)] private float cooldown;
    [SerializeField, Min(0f)] private float damage;

    public float Cooldown => cooldown;
    public float Damage => damage;
}