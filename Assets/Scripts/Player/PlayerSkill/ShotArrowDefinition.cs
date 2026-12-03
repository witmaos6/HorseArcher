using UnityEngine;

[CreateAssetMenu(fileName = "ShotArrowDefinition", menuName = "Skills/Skill Definition/ShotArrowDefinition")]
public class ShotArrowDefinition : SkillDefinition
{
    [SerializeField] private AnimationClip clip;
    [SerializeField] private TransformRequestEvent arrowPointerRequestEvent;

    [Header("Hit")]
    [SerializeField] private Vector2 castSize = new(1.2f, 0.2f);
    [SerializeField] private float castDistance = 10f;
    [SerializeField] private LayerMask targetLayers;

    public AnimationClip Clip => clip;
    public TransformRequestEvent ArrowPointerRequestEvent => arrowPointerRequestEvent;
    public Vector2 CastSize => castSize;
    public float CastDistance => castDistance;
    public LayerMask TargetLayers => targetLayers;
}
