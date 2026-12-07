using System;
using System.Collections.Generic;
using UnityEngine;

// 전용 SkillState가 필요한 경우 SkillDefinitionFeature을 만들어서 사용한다.
public abstract class SkillDefinitionFeature
{
    public abstract SkillStateFeature CreateState();
}

[Serializable]
public sealed class CooldownDefinitionFeature : SkillDefinitionFeature
{
    public float cooldown;

    public override SkillStateFeature CreateState()
    {
        return new CooldownStateFeature();
    }
}

[Serializable]
public sealed class ChargeDefinitionFeature : SkillDefinitionFeature
{
    public float maxChargeTime;

    public override SkillStateFeature CreateState()
    {
        return new ChargeStateFeature();
    }
}