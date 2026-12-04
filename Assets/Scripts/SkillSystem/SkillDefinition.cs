using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

public abstract class SkillDefinition : ScriptableObject
{
    public IEnumerable<SkillFeatureDefinition> GetFeatures()
    {
        Type currentType = GetType();

        while (currentType != null &&
               typeof(SkillDefinition).IsAssignableFrom(currentType))
        {
            FieldInfo[] fields = currentType.GetFields(
                BindingFlags.Instance |
                BindingFlags.Public |
                BindingFlags.NonPublic |
                BindingFlags.DeclaredOnly);

            foreach (FieldInfo field in fields)
            {
                if (!typeof(SkillFeatureDefinition).IsAssignableFrom(field.FieldType))
                {
                    continue;
                }

                if (field.GetValue(this) is SkillFeatureDefinition feature)
                {
                    yield return feature;
                }
            }

            currentType = currentType.BaseType;
        }
    }

    public bool TryGetFeature<T>(out T feature)
    where T : SkillFeatureDefinition
    {
        Type currentType = GetType();

        while (currentType != null &&
               currentType != typeof(ScriptableObject))
        {
            FieldInfo[] fields = currentType.GetFields(
                BindingFlags.Instance |
                BindingFlags.Public |
                BindingFlags.NonPublic |
                BindingFlags.DeclaredOnly);

            foreach (FieldInfo field in fields)
            {
                if (!typeof(T).IsAssignableFrom(field.FieldType))
                    continue;

                feature = field.GetValue(this) as T;

                if (feature != null)
                    return true;
            }

            currentType = currentType.BaseType;
        }

        feature = null;
        return false;
    }
}