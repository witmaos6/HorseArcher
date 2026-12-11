using UnityEngine;

[CreateAssetMenu(fileName = "ShotArrow", menuName = "Skills/Skill Executor/ShotArrow")]
public class ShotArrow : SkillExecutor
{
    private Animator playingAnimator;
    private int previousStateHash;
    private float previousNormalizedTime;

    ShotArrowDefinition shotArrowDefinition;
    ChargeDefinitionFeature chargeFeatureDefinition;
    ChargeStateFeature chargeFeatureState;
    AnimationEventReceiver animationEventReceiver;

    // Pending은 편의성을 위해 Instance에 추가할 수 있음 
    SkillDefinition pendingDefinition;
    SkillState pendingState;
    SkillContext pendingContext;

    bool waitingForAnimationEnd = true;
    bool releasedActive = false;

    GameObject arrowInstance;

    // To do: GiveSkill함수를 추가하여 Skill에 필요한 정보를 미리 설정하도록 수정 할 수 있다

    public override void ActivateSkill(SkillDefinition definition, SkillState state, SkillContext context)
    {
        if (!CanActivateSkill(state))
        {
            EndSkill(definition, state, context);
            return;
        }

        if (definition is not ShotArrowDefinition castedDefinition)
        {
            Debug.LogError($"Expected ShotArrowDefinition, got {definition?.GetType().Name}");
            EndSkill(definition, state, context);
            return;
        }
        shotArrowDefinition = castedDefinition;

        Transform skillOwner = context.Transform;
        AnimationClip clip = shotArrowDefinition.Clips[0];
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
        if (releasedActive == true)
            return;

        if (shotArrowDefinition == null)
        {
            EndSkill(definition, state, context);
            return;
        }
        
        if(!GameEventManager.Raise(shotArrowDefinition.ArrowPointerRequestEvent, out Transform arrowPointerTransform))
        {
            Debug.LogWarning("ArrowPointer Transform Provider가 없습니다.");
            EndSkill(definition, state, context);
            return;
        }

        bool isFullCharge = chargeFeatureState.IsFullCharge;

        Vector2 skillOwnerPosition = context.Transform.position;
        Vector2 direction = ((Vector2)arrowPointerTransform.position - skillOwnerPosition).normalized;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        float castDistance = shotArrowDefinition.CastDistance;
        Vector2 castSize = shotArrowDefinition.CastSize;

        if (isFullCharge)
        {
            float fullLength = (castSize.x + castDistance) * 2f;
            Vector2 fullCastSize = new Vector2(fullLength, castSize.y);
            Vector2 boxCenter = skillOwnerPosition + direction * (fullLength * 0.5f);
            Collider2D[] hitColliders = Physics2D.OverlapBoxAll(boxCenter, fullCastSize, angle, shotArrowDefinition.TargetLayers);

            foreach(Collider2D hitCollider in hitColliders)
            {
                HealthPoint hp = hitCollider.GetComponent<HealthPoint>();
                if(hp != null)
                {
                    hp.TakeDamage(shotArrowDefinition.Damage * 2f);
                }
            }

            DrawLine.DrawBox2D(boxCenter, fullCastSize, angle, Color.red, 1f);
        }
        else
        {
            RaycastHit2D hit = Physics2D.BoxCast(skillOwnerPosition, castSize, angle, direction, castDistance, shotArrowDefinition.TargetLayers);
            if(hit.collider != null)
            {
                HealthPoint hp = hit.collider.GetComponent<HealthPoint>();
                if (hp != null)
                {
                    hp.TakeDamage(shotArrowDefinition.Damage);
                }
            }
            DrawLine.DrawBoxCast2D(skillOwnerPosition, shotArrowDefinition.CastSize, angle, direction, shotArrowDefinition.CastDistance, Color.red, 1f);
        }

        chargeFeatureState.StopCharge();

        CommitCooldown(definition, state);

        GameEventManager.Raise(shotArrowDefinition.ShotArrowEvent);

        Transform skillOwner = context.Transform;
        AnimationClip clip = shotArrowDefinition.Clips[1];
        if (!SkillUtility.TryGetAnimator(skillOwner, clip, out playingAnimator))
        {
            Debug.LogWarning($"'{clip.name}'을 재생할 Animator를 찾지 못했습니다.", skillOwner);
            EndSkill(definition, state, context);
            return;
        }
        animationEventReceiver = playingAnimator.GetComponent<AnimationEventReceiver>();
        if (animationEventReceiver == null)
        {
            EndSkill(definition, state, context);
            return;
        }

        pendingDefinition = definition;
        pendingState = state;
        pendingContext = context;
        waitingForAnimationEnd = true;

        animationEventReceiver.Subscribe("Finished", OnReleaseAnimationFinished);

        arrowInstance = Instantiate(shotArrowDefinition.Arrow, skillOwnerPosition, Quaternion.Euler(0f, 0f, angle - 90f));
        SetArrow();

        SkillUtility.PlayAnimation(skillOwner, clip);
        releasedActive = true;
    }

    void SetArrow()
    {
        if(arrowInstance)
        {
            LifetimeComponent lifetime = arrowInstance.GetComponent<LifetimeComponent>();
            if (lifetime != null)
            {
                float destroyDistance = shotArrowDefinition.CastDistance;
                if (chargeFeatureState.IsFullCharge)
                {
                    destroyDistance *= 2f;
                }
                lifetime.SetDestroyDistance(destroyDistance);
            }
        }
    }

    private void OnReleaseAnimationFinished()
    {
        if (!waitingForAnimationEnd)
            return;

        waitingForAnimationEnd = false;

        animationEventReceiver.Unsubscribe("Finished", OnReleaseAnimationFinished);
        animationEventReceiver = null;

        EndSkill(pendingDefinition, pendingState, pendingContext);

        pendingDefinition = null;
        pendingState = null;
        pendingContext = null;
    }

    protected override void OnEndSkill(SkillDefinition definition, SkillState state, SkillContext context)
    {
        if (playingAnimator != null)
        {
            playingAnimator.Play(previousStateHash, 0, previousNormalizedTime);
            playingAnimator = null;

            releasedActive = false;
        }
    }
}
