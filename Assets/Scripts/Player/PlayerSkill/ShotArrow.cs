using UnityEngine;

[CreateAssetMenu(fileName = "ShotArrow", menuName = "Skills/Skill Executor/ShotArrow")]
public class ShotArrow : SkillExecutor
{
    private Animator playingAnimator;
    private int previousStateHash;
    private float previousNormalizedTime;

    public override void ActivateSkill(SkillDefinition definition, SkillState state, SkillContext context)
    {
        if (definition is not ShotArrowDefinition shotArrowDefinition)
        {
            Debug.LogError($"Expected ShotArrowDefinition, got {definition?.GetType().Name}");
            return;
        }

        Transform skillOwner = context.Transform;
        AnimationClip clip = shotArrowDefinition.clip;

        if (!SkillUtility.TryGetAnimator(skillOwner, clip, out playingAnimator))
        {
            Debug.LogWarning($"'{clip.name}'을 재생할 Animator를 찾지 못했습니다.", skillOwner);
            return;
        }

        AnimatorStateInfo currentState = playingAnimator.GetCurrentAnimatorStateInfo(0);
        previousStateHash = currentState.fullPathHash;
        previousNormalizedTime = currentState.normalizedTime;

        SkillUtility.PlayAnimation(skillOwner, clip);
    }

    public override void InputReleased(SkillDefinition definition, SkillState state, SkillContext context)
    {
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
