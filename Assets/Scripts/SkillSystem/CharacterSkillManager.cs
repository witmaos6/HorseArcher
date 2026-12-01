using System.Collections.Generic;
using UnityEngine;

public sealed class CharacterSkillManager : MonoBehaviour
{
    private readonly Dictionary<SkillID, SkillInstance> skills = new();

    public bool GiveSkill(SkillEntry entry)
    {
        if (entry == null)
        {
            Debug.LogError("등록할 SkillEntry가 null입니다.", this);
            return false;
        }

        SkillID id = entry.SkillID;

        if (skills.ContainsKey(id))
        {
            Debug.LogError($"중복 SkillID 등록: {id}", this);
            return false;
        }

        SkillInstance instance = SkillInstance.Create(entry);

        if (instance == null)
        {
            Debug.LogError($"SkillInstance 생성에 실패했습니다. SkillID: {id}", this);
            return false;
        }

        skills.Add(id, instance);
        return true;
    }

    public bool TryActivateSkill(SkillID id)
    {
        if (!TryGetSkill(id, out SkillInstance instance))
            return false;

        instance.Activate(this);
        return true;
    }

    public bool InputPressed(SkillID id)
    {
        if (!TryGetSkill(id, out SkillInstance instance))
            return false;

        instance.InputPressed(this);
        return true;
    }

    public bool InputReleased(SkillID id)
    {
        if (!TryGetSkill(id, out SkillInstance instance))
            return false;

        instance.InputReleased(this);
        return true;
    }

    public bool TryGetSkill(SkillID id, out SkillInstance instance)
    {
        if (skills.TryGetValue(id, out instance))
            return true;

        Debug.LogWarning($"등록되지 않은 SkillID 요청: {id}", this);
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
}