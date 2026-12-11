using UnityEngine;
using UnityEngine.UIElements;

[CreateAssetMenu(fileName = "DashExecutor", menuName = "Skills/Skill Executor/DashExecutor")]
public class DashExecutor : SkillExecutor
{
    DashDefinition dashDefinition;
    Transform skillOwner;

    private Animator playingAnimator;
    private int previousStateHash;
    private float previousNormalizedTime;

    [SerializeField] string finishedKey = "Finished";

    SkillDefinition pendingDefinition;
    SkillState pendingState;
    SkillContext pendingContext;

    AnimationEventReceiver animationEventReceiver;

    public override void ActivateSkill(SkillDefinition definition, SkillState state, SkillContext context)
    {
        if (!CanActivateSkill(state))
        {
            EndSkill(definition, state, context);
            return;
        }

        if (definition is not DashDefinition castedDefinition)
        {
            Debug.LogError($"Expected DashDefinition, got {definition?.GetType().Name}");
            EndSkill(definition, state, context);
            return;
        }
        dashDefinition = castedDefinition;

        skillOwner = context.Transform;
        AnimationClip clip = dashDefinition.Clip;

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

        animationEventReceiver.Subscribe(finishedKey, OnAnimationEnd);

        Rigidbody2D rb = skillOwner.GetComponent<Rigidbody2D>();
        if(rb == null)
        {
            EndSkill(definition, state, context);
            return;
        }

        Vector2 dashDir = -skillOwner.up; // 방향 정보를 Definition에 추가할 수 있음
        Vector2 dashVelocity = dashDir * dashDefinition.DashVelocity;

        rb.linearVelocity = Vector2.zero;
        rb.AddForce(dashVelocity, ForceMode2D.Impulse);

        AnimatorStateInfo currentState = playingAnimator.GetCurrentAnimatorStateInfo(0);
        previousStateHash = currentState.fullPathHash;
        previousNormalizedTime = currentState.normalizedTime;

        SkillUtility.PlayAnimation(skillOwner, clip);

        pendingDefinition = definition;
        pendingState = state;
        pendingContext = context;

        // 임시
        EnemySkillController enemySkillController = skillOwner.GetComponent<EnemySkillController>();
        if(enemySkillController != null)
        {
            enemySkillController.SetState(EnemyState.Skill);
        }

        CommitCooldown(definition, state);
    }

    void OnAnimationEnd()
    {
        if (playingAnimator != null)
        {
            playingAnimator.Play(previousStateHash, 0, previousNormalizedTime);
            playingAnimator = null;
        }

        // 임시
        EnemySkillController enemySkillController = skillOwner.GetComponent<EnemySkillController>();
        if (enemySkillController != null)
        {
            enemySkillController.SetState(EnemyState.Alive);
        }

        EndSkill(pendingDefinition, pendingState, pendingContext);
    }
}
