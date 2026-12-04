using UnityEngine;

[CreateAssetMenu(fileName = "ShotArrow", menuName = "Skills/Skill Executor/ShotArrow")]
public class ShotArrow : SkillExecutor
{
    private Animator playingAnimator;
    private int previousStateHash;
    private float previousNormalizedTime;

    ChargeFeatureDefinition chargeFeatureDefinition;
    ChargeFeatureState chargeFeatureState;

    public override void ActivateSkill(SkillDefinition definition, SkillState state, SkillContext context)
    {
        if (IsOnCooldown(definition, state))
        {
            EndSkill(definition, state, context);
            return;
        }

        if (definition is not ShotArrowDefinition shotArrowDefinition)
        {
            Debug.LogError($"Expected ShotArrowDefinition, got {definition?.GetType().Name}");
            EndSkill(definition, state, context);
            return;
        }

        Transform skillOwner = context.Transform;
        AnimationClip clip = shotArrowDefinition.Clip;

        if (!SkillUtility.TryGetAnimator(skillOwner, clip, out playingAnimator))
        {
            Debug.LogWarning($"'{clip.name}'을 재생할 Animator를 찾지 못했습니다.", skillOwner);
            EndSkill(definition, state, context);
            return;
        }

        if(!state.TryGetFeature(out chargeFeatureState))
        {
            EndSkill(definition, state, context);
            return;
        }

        if(!definition.TryGetFeature(out chargeFeatureDefinition))
        {
            EndSkill(definition, state, context);
            return;
        }

        chargeFeatureState.StartCharge(chargeFeatureDefinition.maxChargeTime);

        AnimatorStateInfo currentState = playingAnimator.GetCurrentAnimatorStateInfo(0);
        previousStateHash = currentState.fullPathHash;
        previousNormalizedTime = currentState.normalizedTime;

        SkillUtility.PlayAnimation(skillOwner, clip);
    }

    public override void InputReleased(SkillDefinition definition, SkillState state, SkillContext context)
    {
        if (definition is not ShotArrowDefinition shotArrowDefinition)
        {
            Debug.LogError($"Expected ShotArrowDefinition, got {definition?.GetType().Name}");
            EndSkill(definition, state, context);
            return;
        }
        
        if(!GameEventManager.Raise(shotArrowDefinition.ArrowPointerRequestEvent, out Transform arrowPointerTransform))
        {
            Debug.LogWarning("ArrowPointer Transform Provider가 없습니다.");
            EndSkill(definition, state, context);
            return;
        }

        if (chargeFeatureDefinition == null || chargeFeatureState == null)
            return;

        Vector2 skillOwnerPosition = context.Transform.position;
        Vector2 direction = ((Vector2)arrowPointerTransform.position - skillOwnerPosition).normalized;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        // To do: 풀 차징 시 오버랩 히트박스가 되도록 변경
        RaycastHit2D hit = Physics2D.BoxCast(skillOwnerPosition, shotArrowDefinition.CastSize, angle, direction, shotArrowDefinition.CastDistance, shotArrowDefinition.TargetLayers);
        if(hit.collider != null)
        {
            HealthPoint hp = hit.collider.GetComponent<HealthPoint>();
            if (hp != null)
            {
                float applyDamage = shotArrowDefinition.Damage * (chargeFeatureState.CurrentCharge + 1f);
                hp.TakeDamage(applyDamage);
            }
        }

        chargeFeatureState.StopCharge();

        DrawLine.DrawBoxCast2D(skillOwnerPosition, shotArrowDefinition.CastSize, angle, direction, shotArrowDefinition.CastDistance, Color.red, 1f);

        CommitCooldown(definition, state);
        // to do: 발사 후 애니메이션 재생 후 완료 시 EndSkill 호출
        EndSkill(definition, state, context);
    }

    protected override void OnEndSkill(SkillDefinition definition, SkillState state, SkillContext context)
    {
        if(playingAnimator != null)
        {
            playingAnimator.Play(previousStateHash, 0, previousNormalizedTime);
            playingAnimator = null;
        }
    }
}
