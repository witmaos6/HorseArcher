using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterSkillManager))]
public sealed class PlayerSkillInput : MonoBehaviour
{
    private sealed class ActiveBinding
    {
        public InputAction Action;
        public Action<InputAction.CallbackContext> StartedCallback;
        public Action<InputAction.CallbackContext> ReleasedCallback;
    }

    [SerializeField] private PlayerSkillList skillList;

    private CharacterSkillManager skillManager;
    private readonly List<ActiveBinding> activeBindings = new();

    private void Awake()
    {
        skillManager = GetComponent<CharacterSkillManager>();

        if (skillList == null)
        {
            Debug.LogError("PlayerSkillList is not assigned.", this);
            enabled = false;
            return;
        }

        foreach (PlayerSkillEntry entry in skillList.Skills)
        {
            if (entry?.Skill != null)
                skillManager.GiveSkill(entry.Skill);
        }
    }

    private void OnEnable()
    {
        SubscribeBindings();
    }

    private void OnDisable()
    {
        UnsubscribeBindings();
    }

    private void OnSkillStarted(SkillID skillID)
    {
        if (skillManager.IsActive(skillID))
            skillManager.InputPressed(skillID);
        else
            skillManager.TryActivateSkill(skillID);
    }

    private void OnSkillReleased(SkillID skillID)
    {
        skillManager.InputReleased(skillID);
    }

    private void SubscribeBindings()
    {
        UnsubscribeBindings();

        if (skillList == null)
            return;

        foreach (PlayerSkillEntry binding in skillList.Skills)
        {
            if (binding == null || binding.Input == null || binding.Input.action == null || binding.Skill == null)
            {
                Debug.LogWarning("PlayerSkillList has an incomplete skill input entry.", this);
                continue;
            }

            InputAction action = binding.Input.action;
            SkillID skillID = binding.Skill.SkillID;

            var runtimeBinding = new ActiveBinding
            {
                Action = action,
                StartedCallback = _ => OnSkillStarted(skillID),
                ReleasedCallback = _ => OnSkillReleased(skillID)
            };

            action.started += runtimeBinding.StartedCallback;
            action.canceled += runtimeBinding.ReleasedCallback;
            action.Enable();
            activeBindings.Add(runtimeBinding);
        }
    }

    private void UnsubscribeBindings()
    {
        foreach (ActiveBinding binding in activeBindings)
        {
            binding.Action.started -= binding.StartedCallback;
            binding.Action.canceled -= binding.ReleasedCallback;
            binding.Action.Disable();
        }

        activeBindings.Clear();
    }
}
