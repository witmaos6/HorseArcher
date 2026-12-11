using UnityEngine;

[CreateAssetMenu(fileName = "EvadeDefinition", menuName = "Skills/Skill Definition/EvadeDefinition")]
public class EvadeDefinition : SkillDefinition
{
    [SerializeField] AnimationClip clip;
    public AnimationClip Clip => clip;

    [SerializeField] float evadeDistance = 5f;
    public float EvadeDistance => evadeDistance;

    [SerializeField] CooldownDefinitionFeature cooldownDefinitionFeature;
    public CooldownDefinitionFeature CooldownDefinitionFeature => cooldownDefinitionFeature;
}
