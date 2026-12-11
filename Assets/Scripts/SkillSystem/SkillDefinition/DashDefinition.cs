using UnityEngine;

[CreateAssetMenu(fileName = "DashDefinition", menuName = "Skills/Skill Definition/DashDefinition")]
public class DashDefinition : SkillDefinition
{
    [SerializeField] AnimationClip clip;
    public AnimationClip Clip => clip;

    [SerializeField] float dashVelocity;
    public float DashVelocity => dashVelocity;

    [SerializeField] CooldownDefinitionFeature cooldownDefinitionFeature;
    public CooldownDefinitionFeature CooldownDefinitionFeature => cooldownDefinitionFeature;
}
