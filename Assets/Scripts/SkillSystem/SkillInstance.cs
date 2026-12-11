using System;
using static SkillExecutor;

[Serializable]
public sealed class SkillInstance
{
    public SkillDefinition Definition { get; }
    public SkillExecutor Executor { get; }
    public SkillState State { get; }

    public SkillInstance(SkillDefinition definition, SkillExecutor executor)
    {
        Definition = definition ?? throw new ArgumentNullException(nameof(definition));

        Executor = executor ?? throw new ArgumentNullException(nameof(executor));

        State = new SkillState();

        foreach(SkillDefinitionFeature feature in Definition.GetFeatures())
        {
            if(feature == null)
                continue;

            SkillStateFeature featureState = feature.CreateState();

            if(featureState == null)
            {
                throw new InvalidOperationException($"{feature.GetType().Name} failed to create its state.");
            }
            State.AddFeature(featureState);
        }
    }

    public static SkillInstance Create(SkillEntry entry)
    {
        if (entry == null)
            return null;

        if (entry.Definition == null || entry.Executor == null)
            return null;

        SkillExecutor runtimeExecutor = UnityEngine.Object.Instantiate(entry.Executor);
        runtimeExecutor.name = $"{entry.Executor.name} (Runtime)";

        return new SkillInstance(entry.Definition, runtimeExecutor);
    }
    public bool CanActivateSkill()
    {
        if(State == null) return false;

        return Executor.CanActivateSkill(State);
    }

    public bool IsActivate()
    {
        return State.IsActive;
    }

    public bool Activate(SkillContext context)
    {
        if (!State.TryBegin())
            return false;

        try
        {
            Executor.ActivateSkill(Definition, State, context);
            return true;
        }
        catch
        {
            State.End();
            throw;
        }
    }

    public void InputPressed(SkillContext context)
    {
        if (State.IsActive)
            Executor.InputPressed(Definition, State, context);
    }

    public void InputReleased(SkillContext context)
    {
        if (State.IsActive)
            Executor.InputReleased(Definition, State, context);
    }

    public void EndSkill(SkillContext context)
    {
        if (!State.IsActive)
            return;

        Executor.EndSkill(Definition, State, context);
    }

    public void BindingEndSkill(Action action)
    {
        Executor.endSkillDelegate += () => action();
    }
}
