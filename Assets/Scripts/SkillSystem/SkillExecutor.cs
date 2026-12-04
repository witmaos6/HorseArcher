using UnityEngine;

public abstract class SkillExecutor : ScriptableObject
{
    public abstract void ActivateSkill(
        SkillDefinition definition,
        SkillState state,
        SkillContext context);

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

        if(!definition.TryGetFeature(out CooldownFeatureDefinition cooldownFeatureDefinition))
        {
            Debug.Log("Definition null");
            return false;
        }

        if (!state.TryGetFeature(out CooldownFeatureState cooldownFeatureState))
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

    protected bool IsOnCooldown(SkillDefinition definition, SkillState state)
    {
        if (definition == null || state == null)
            return false;

        if (!definition.TryGetFeature(out CooldownFeatureDefinition cooldownFeatureDefinition))
        {
            Debug.Log("Definition null");
            return false;
        }

        if (!state.TryGetFeature(out CooldownFeatureState cooldownFeatureState))
        {
            Debug.Log("state null");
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
        }
    }

    protected abstract void OnEndSkill(
        SkillDefinition definition,
        SkillState state,
        SkillContext context);
}
