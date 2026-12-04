using UnityEngine;

[CreateAssetMenu(fileName = "ShotArrowDefinition", menuName = "Skills/Skill Definition/ShotArrowDefinition")]
public class ShotArrowDefinition : SkillDefinition
{
    [SerializeField] AnimationClip clip;
    public AnimationClip Clip => clip;

    [SerializeField] CooldownFeatureDefinition cooldownFeatureDefinition;
    public CooldownFeatureDefinition CooldownFeatureDefinition => cooldownFeatureDefinition;

    [SerializeField] TransformRequestEvent arrowPointerRequestEvent;
    public TransformRequestEvent ArrowPointerRequestEvent => arrowPointerRequestEvent;

    [SerializeField] ChargeFeatureDefinition chargeFeatureDefinition;
    public ChargeFeatureDefinition ChargeFeatureDefinition => chargeFeatureDefinition;

    [Header("Hit")]
    [SerializeField] float damage = 10f;
    [SerializeField] private Vector2 castSize = new(1.2f, 0.2f);
    [SerializeField] private float castDistance = 10f;
    [SerializeField] private LayerMask targetLayers;

    public float Damage => damage;
    public Vector2 CastSize => castSize;
    public float CastDistance => castDistance;
    public LayerMask TargetLayers => targetLayers;
}
