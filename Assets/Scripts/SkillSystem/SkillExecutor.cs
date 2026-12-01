using UnityEngine;

public abstract class SkillExecutor : ScriptableObject
{
    public abstract void ActivateSkill(
        SkillDefinition definition,
        SkillState state,
        CharacterSkillManager manager);

    public virtual void InputPressed(
        SkillDefinition definition,
        SkillState state,
        CharacterSkillManager manager)
    { }

    public virtual void InputReleased(
        SkillDefinition definition,
        SkillState state,
        CharacterSkillManager manager)
    { }
}