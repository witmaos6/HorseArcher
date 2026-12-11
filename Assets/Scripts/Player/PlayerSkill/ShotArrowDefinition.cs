using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ShotArrowDefinition", menuName = "Skills/Skill Definition/ShotArrowDefinition")]
public class ShotArrowDefinition : SkillDefinition
{
    [SerializeField] List<AnimationClip> clips;
    public List<AnimationClip> Clips => clips;

    [SerializeField] CooldownDefinitionFeature cooldownFeatureDefinition;
    public CooldownDefinitionFeature CooldownFeatureDefinition => cooldownFeatureDefinition;

    [SerializeField] TransformRequestEvent arrowPointerRequestEvent;
    public TransformRequestEvent ArrowPointerRequestEvent => arrowPointerRequestEvent;

    [SerializeField] ChargeDefinitionFeature chargeFeatureDefinition;
    public ChargeDefinitionFeature ChargeFeatureDefinition => chargeFeatureDefinition;

    [SerializeField] GameObject arrow;
    public GameObject Arrow => arrow;

    [SerializeField] GameEvent shotArrowEvent;
    public GameEvent ShotArrowEvent => shotArrowEvent;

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
