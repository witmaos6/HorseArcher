using System;
using UnityEngine;

// [CreateAssetMenu(fileName = "{ExecutorName}", menuName = "Skills/Skill Executor/{ExecutorName}")]
// CreateAssetMenu 이름 참조
public abstract class SkillExecutor : ScriptableObject
{
    public delegate void EndSkillDelegate();
    public EndSkillDelegate endSkillDelegate;

    public virtual bool CanActivateSkill(SkillState state)
    {
        return !IsOnCooldown(state);
    }
    public virtual void ActivateSkill(SkillDefinition definition, SkillState state, SkillContext context)
    {
    }

    public virtual void InputPressed(
        SkillDefinition definition,
        SkillState state,
        SkillContext context)
    { }

    public virtual void InputReleased(
        SkillDefinition definition,
        SkillState state,
        SkillContext context)
    { }

    // 쿨다운 적용은 자주 사용하므로 예외적으로 API 추가
    protected bool CommitCooldown(SkillDefinition definition, SkillState state)
    {
        if (definition == null || state == null)
            return false;

        if(!definition.TryGetFeature(out CooldownDefinitionFeature cooldownFeatureDefinition))
        {
            return true; // 쿨다운이 없을 경우 사용 가능으로 간주
        }

        if (!state.TryGetFeature(out CooldownStateFeature cooldownFeatureState))
        {
            Debug.Log("state null");
            return false;
        }

        if (cooldownFeatureState.IsOnCooldown)
        {
            return false;
        }

        cooldownFeatureState.StartCooldown(cooldownFeatureDefinition.cooldown);       
        return true;
    }

    protected bool IsOnCooldown(SkillState state)
    {
        if (state == null)
        {
            return false;
        }

        if (!state.TryGetFeature(out CooldownStateFeature cooldownFeatureState))
        {
            return false;
        }

        return cooldownFeatureState.IsOnCooldown;
    }

    public void EndSkill(
        SkillDefinition definition,
        SkillState state,
        SkillContext context)
    {
        try
        {
            OnEndSkill(definition, state, context);
        }
        finally
        {
            state.End();
            endSkillDelegate?.Invoke();
        }
    }

    protected virtual void OnEndSkill(SkillDefinition definition, SkillState state, SkillContext context) { }
}
