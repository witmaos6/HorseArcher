using UnityEngine;

[CreateAssetMenu(fileName = "ShotArrowDefinition", menuName = "Skills/Skill Definition/ShotArrowDefinition")]
public class ShotArrowDefinition : SkillDefinition
{
    [SerializeField] public AnimationClip clip;
    [SerializeField] public Transform shotTransform;
}
