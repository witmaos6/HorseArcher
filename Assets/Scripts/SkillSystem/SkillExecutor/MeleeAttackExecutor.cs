using UnityEngine;

[CreateAssetMenu(fileName = "MeleeAttackExecutor", menuName = "Skills/Skill Executor/MeleeAttackExecutor")]
public class MeleeAttackExecutor : SkillExecutor
{
    MeleeAttackDefinition meleeAttackDefinition;

    private Animator playingAnimator;
    private int previousStateHash;
    private float previousNormalizedTime;

    AnimationEventReceiver receiver;
    [SerializeField] string attackKey = "MeleeAttack";
    [SerializeField] string finishedKey = "Finished";

    Transform skillOwner;

    SkillDefinition pendingDefinition;
    SkillState pendingState;
    SkillContext pendingContext;

    public override void ActivateSkill(SkillDefinition definition, SkillState state, SkillContext context)
    {
        if (!CanActivateSkill(state))
        {
            EndSkill(definition, state, context);
            return;
        }

        if (definition is not MeleeAttackDefinition castedDefinition)
        {
            Debug.LogError($"Expected MeleeDefinition, got {definition?.GetType().Name}");
            EndSkill(definition, state, context);
            return;
        }
        meleeAttackDefinition = castedDefinition;

        skillOwner = context.Transform;
        AnimationClip clip = meleeAttackDefinition.Clip;
        if (!SkillUtility.TryGetAnimator(skillOwner, clip, out playingAnimator))
        {
            Debug.LogWarning($"'{clip.name}'을 재생할 Animator를 찾지 못했습니다.", skillOwner);
            EndSkill(definition, state, context);
            return;
        }

        receiver = playingAnimator.GetComponent<AnimationEventReceiver>();
        if (receiver == null)
        {
            Debug.LogWarning("AnimationEventReceiver is null", skillOwner);
            EndSkill(definition, state, context);
            return;
        }

        receiver.Subscribe(attackKey, OnAttack);
        receiver.Subscribe(finishedKey, OnFinished);

        AnimatorStateInfo currentState = playingAnimator.GetCurrentAnimatorStateInfo(0);
        previousStateHash = currentState.fullPathHash;
        previousNormalizedTime = currentState.normalizedTime;

        pendingDefinition = definition;
        pendingState = state;
        pendingContext = context;

        SkillUtility.PlayAnimation(skillOwner, clip);
    }

    private void OnAttack()
    {
        Vector3 forward = -skillOwner.up; // enum to direction으로 변경할 수 있음
        float skillOwnerForward = Mathf.Atan2(forward.y, forward.x) * Mathf.Rad2Deg;
        Collider2D collider2D = Physics2D.OverlapBox(skillOwner.position, meleeAttackDefinition.CastSize, skillOwnerForward, meleeAttackDefinition.TargetLayers);

        DrawLine.DrawBox2D(skillOwner.position, meleeAttackDefinition.CastSize, skillOwnerForward, Color.red, 1f);

        if (collider2D != null)
        {
            HealthPoint hp = collider2D.GetComponent<HealthPoint>();
            if (hp != null)
            {
                hp.TakeDamage(meleeAttackDefinition.Damage);
            }
        }
    }

    void OnFinished()
    {
        EndSkill(pendingDefinition, pendingState, pendingContext);
    }

    protected override void OnEndSkill(SkillDefinition definition, SkillState state, SkillContext context)
    {
        if (playingAnimator != null)
        {
            playingAnimator.Play(previousStateHash, 0, previousNormalizedTime);
            playingAnimator = null;
        }
        if (receiver != null)
        {
            receiver.Unsubscribe(attackKey, OnAttack);
            receiver.Unsubscribe(finishedKey, OnFinished);
            receiver = null;
        }

        // To do: State 조정 필요
    }
}
