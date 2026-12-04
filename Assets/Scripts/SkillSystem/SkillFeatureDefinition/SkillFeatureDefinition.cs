using System;
using System.Collections.Generic;
using UnityEngine;

// 전용 SkillState가 필요한 경우 SkillFeatureDefinition을 만들어서 사용한다.
public abstract class SkillFeatureDefinition
{
    public abstract SkillFeatureState CreateState();
}

[Serializable]
public sealed class CooldownFeatureDefinition : SkillFeatureDefinition
{
    public float cooldown;

    public override SkillFeatureState CreateState()
    {
        return new CooldownFeatureState();
    }
}

[Serializable]
public sealed class AnimationFeatureDefinition : SkillFeatureDefinition
{
    public List<AnimationClip> animationList;

    public override SkillFeatureState CreateState()
    {
        return new AnimationFeatureState();
    }
}

[Serializable]
public sealed class ChargeFeatureDefinition : SkillFeatureDefinition
{
    public float maxChargeTime;

    public override SkillFeatureState CreateState()
    {
        return new ChargeFeatureState();
    }
}