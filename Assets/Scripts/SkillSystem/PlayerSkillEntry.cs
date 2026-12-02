using System;
using UnityEngine;
using UnityEngine.InputSystem;

[Serializable]
public sealed class PlayerSkillEntry
{
    [SerializeField] private SkillEntry skill;
    [SerializeField] private InputActionReference input;

    public SkillEntry Skill => skill;
    public InputActionReference Input => input;
}
