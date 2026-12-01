using System;

[Serializable]
public sealed class SkillInstance
{
    public SkillDefinition Definition { get; }
    public SkillExecutor Executor { get; }
    public SkillState State { get; }

    public SkillInstance(
        SkillDefinition definition,
        SkillExecutor executor)
    {
        Definition = definition
            ?? throw new ArgumentNullException(nameof(definition));

        Executor = executor
            ?? throw new ArgumentNullException(nameof(executor));

        State = new SkillState();
    }

    public static SkillInstance Create(SkillEntry entry)
    {
        if (entry == null)
            return null;

        return new SkillInstance(entry.Definition, entry.Executor);
    }

    public void Activate(CharacterSkillManager manager)
    {
        Executor.ActivateSkill(Definition, State, manager);
    }

    public void InputPressed(CharacterSkillManager manager)
    {
        Executor.InputPressed(Definition, State, manager);
    }

    public void InputReleased(CharacterSkillManager manager)
    {
        Executor.InputReleased(Definition, State, manager);
    }
}