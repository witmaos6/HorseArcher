using System;
using System.Collections.Generic;

[Serializable]
public class SkillState
{
    private readonly Dictionary<Type, SkillFeatureState> features = new();

    public void AddFeature(SkillFeatureState feature)
    {
        features.Add(feature.GetType(), feature);
    }

    public bool TryGetFeature<T>(out T feature) where T : SkillFeatureState
    {
        if (features.TryGetValue(typeof(T), out SkillFeatureState value))
        {
            feature = value as T;
            return feature != null;
        }

        feature = null;
        return false;
    }

    public bool IsActive { get; private set; }

    public bool TryBegin()
    {
        if (IsActive)
            return false;

        IsActive = true;
        return true;
    }

    public void Tick(float deltaTime)
    {
        foreach (SkillFeatureState feature in features.Values)
        {
            feature.Tick(deltaTime);
        }
    }

    public void End()
    {
        IsActive = false;
    }
}