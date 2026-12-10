using UnityEngine;


[CreateAssetMenu(fileName = "MeleeAttackDefinition", menuName = "Skills/Skill Definition/MeleeAttackDefinition")]
public class MeleeAttackDefinition : SkillDefinition
{
    [SerializeField] AnimationClip clip;
    public AnimationClip Clip => clip;

    [Header("Hit")]
    [SerializeField] float damage = 10f;
    [SerializeField] private Vector2 castSize = new(1f, 1f);
    [SerializeField] private LayerMask targetLayers;

    public float Damage => damage;
    public Vector2 CastSize => castSize;
    public LayerMask TargetLayers => targetLayers;
}
