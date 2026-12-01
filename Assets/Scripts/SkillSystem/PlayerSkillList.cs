using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "PlayerSkillList", menuName = "Skills/Player Skill List")]
public class PlayerSkillList : ScriptableObject
{
    [SerializeField] private List<SkillEntry> skills = new();
}
