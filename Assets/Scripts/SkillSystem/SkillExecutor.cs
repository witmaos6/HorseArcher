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
