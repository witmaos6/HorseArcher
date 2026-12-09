using UnityEngine;

public abstract class SkillExecutor : ScriptableObject
{
    public virtual bool CanActivateSkill(SkillState state)
    {
        return IsOnCooldown(state);
    }
    public virtual void ActivateSkill(SkillDefinition definition, SkillState state, SkillContext context)
    {
        if (!CanActivateSkill(state))
            return;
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
            Debug.Log("state is null");
            return true;
        }

        if (!state.TryGetFeature(out CooldownStateFeature cooldownFeatureState))
        {
            Debug.Log("cooldownFeature is null");
            return true;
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
        }
    }

    protected abstract void OnEndSkill(
        SkillDefinition definition,
        SkillState state,
        SkillContext context);
}
