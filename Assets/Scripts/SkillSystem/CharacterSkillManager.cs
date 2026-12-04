using System.Collections.Generic;
using UnityEngine;

public sealed class CharacterSkillManager : MonoBehaviour
{
    private readonly Dictionary<SkillID, SkillInstance> skills = new();
    private SkillContext context;

    private void Awake()
    {
        context = new SkillContext(transform);
    }

    private void OnDestroy()
    {
        foreach (SkillInstance skill in skills.Values)
        {
            if (skill.Executor != null)
                Destroy(skill.Executor);
        }

        skills.Clear();
    }

    public bool GiveSkill(SkillEntry entry)
    {
        if (entry == null)
        {
            Debug.LogError("SkillEntry is null.", this);
            return false;
        }

        SkillID id = entry.SkillID;

        if (skills.ContainsKey(id))
        {
            Debug.LogError($"already exist SkillID : {id}", this);
            return false;
        }

        SkillInstance instance = SkillInstance.Create(entry);

        if (instance == null)
        {
            Debug.LogError($"Create Failed SkillInstance . SkillID: {id}", this);
            return false;
        }

        skills.Add(id, instance);
        return true;
    }

    public bool IsActive(SkillID id)
    {
        if(!TryGetSkill(id, out SkillInstance instance))
        {
            return false;
        }
        return instance.IsActivate();
    }

    public bool TryActivateSkill(SkillID id)
    {
        if (!TryGetSkill(id, out SkillInstance instance))
            return false;

        return instance.Activate(context);
    }

    public bool InputPressed(SkillID id)
    {
        if (!TryGetSkill(id, out SkillInstance instance))
            return false;

        instance.InputPressed(context);
        return true;
    }

    public bool InputReleased(SkillID id)
    {
        if (!TryGetSkill(id, out SkillInstance instance))
            return false;

        instance.InputReleased(context);
        return true;
    }

    public bool TryGetSkill(SkillID id, out SkillInstance instance)
    {
        if (skills.TryGetValue(id, out instance))
            return true;

        Debug.LogWarning($"Not exist SkillID: {id}", this);
        return false;
    }

    private void Update()
    {
        float deltaTime = Time.deltaTime;

        foreach (SkillInstance skill in skills.Values)
        {
            if (skill.State.IsOnCooldown)
                skill.State.Tick(deltaTime);
        }
    }

    public bool TryGetCooldown(SkillID id, out float currentCooldown, out float totalCooldown)
    {
        currentCooldown = 0f;
        totalCooldown = 0f;
        if(!TryGetSkill(id, out SkillInstance skill))
            return false;

        currentCooldown = skill.State.CurrentCooldown;
        totalCooldown = skill.Definition.Cooldown;
        return true;
    }
}
