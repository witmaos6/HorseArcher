using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

// [CreateAssetMenu(fileName = "{DefinitionName}", menuName = "Skills/Skill Definition/{DefinitionName}")]
// CreateAssetMenu 이름 참조
public abstract class SkillDefinition : ScriptableObject
{
    public IEnumerable<SkillDefinitionFeature> GetFeatures()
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
                if (!typeof(SkillDefinitionFeature).IsAssignableFrom(field.FieldType))
                {
                    continue;
                }

                if (field.GetValue(this) is SkillDefinitionFeature feature)
                {
                    yield return feature;
                }
            }

            currentType = currentType.BaseType;
        }
    }

    public bool TryGetFeature<T>(out T feature)
    where T : SkillDefinitionFeature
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