using System;
using UnityEngine;

[Serializable]
public struct SkillID : IEquatable<SkillID>
{
    [SerializeField] private int value;
    public int Value => value;

    public SkillID(int value) => this.value = value;

    public bool Equals(SkillID other) => value == other.value;
    public override bool Equals(object obj) =>
        obj is SkillID other && Equals(other);

    public override int GetHashCode() => value;
    public override string ToString() => value.ToString();

    public static implicit operator SkillID(int value) => new(value);
    public static implicit operator int(SkillID id) => id.value;
}