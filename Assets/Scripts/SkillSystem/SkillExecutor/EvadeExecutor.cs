using UnityEngine;

[CreateAssetMenu(fileName = "EvadeExecutor", menuName = "Skills/Skill Executor/EvadeExecutor")]

public class EvadeExecutor : SkillExecutor
{
    EvadeDefinition evadeDefinition;

    private Animator playingAnimator;
    private int previousStateHash;
    private float previousNormalizedTime;

    AnimationEventReceiver receiver;
    [SerializeField] string finishedKey = "Finished";

    SkillDefinition pendingDefinition;
    SkillState pendingState;
    SkillContext pendingContext;

    Transform skillOwner;

    public override void ActivateSkill(SkillDefinition definition, SkillState state, SkillContext context)
    {
        if(!CanActivateSkill(state))
        {
            EndSkill(definition, state, context);
            return;
        }

        if(definition is not EvadeDefinition castedDefinition)
        {
            Debug.LogError($"Expected EvadeDefinition, got {definition?.GetType().Name}");
            EndSkill(definition, state, context);
            return;
        }
        evadeDefinition = castedDefinition;

        skillOwner = context.Transform;
        AnimationClip clip = evadeDefinition.Clip;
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
        receiver.Subscribe(finishedKey, OnFinished);

        AnimatorStateInfo currentState = playingAnimator.GetCurrentAnimatorStateInfo(0);
        previousStateHash = currentState.fullPathHash;
        previousNormalizedTime = currentState.normalizedTime;

        pendingDefinition = definition;
        pendingState = state;
        pendingContext = context;


        Rigidbody2D rb = skillOwner.GetComponent<Rigidbody2D>();
        if (rb == null)
        {
            EndSkill(definition, state, context);
            return;
        }

        Vector2 dashDir = RandomDashDirection(); // 방향 정보를 Definition에 추가할 수 있음
        Vector2 dashVelocity = dashDir * evadeDefinition.EvadeDistance;

        rb.linearVelocity = Vector2.zero;
        rb.AddForce(dashVelocity, ForceMode2D.Impulse);

        SkillUtility.PlayAnimation(skillOwner, clip);

        // 임시
        EnemySkillController enemySkillController = skillOwner.GetComponent<EnemySkillController>();
        if (enemySkillController != null)
        {
            enemySkillController.SetState(EnemyState.Skill);
        }
    }

    Vector2 RandomDashDirection()
    {
        if (skillOwner == null)
            return Vector2.zero;

        int Index = Random.Range(0, 2);
        if(Index == 0)
        {
            return skillOwner.right;           
        }
        return -skillOwner.right;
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
            receiver.Unsubscribe(finishedKey, OnFinished);
            receiver = null;
        }

        // 임시
        EnemySkillController enemySkillController = skillOwner.GetComponent<EnemySkillController>();
        if (enemySkillController != null)
        {
            enemySkillController.SetState(EnemyState.Alive);
        }
        // To do: State 조정 필요
    }
}
