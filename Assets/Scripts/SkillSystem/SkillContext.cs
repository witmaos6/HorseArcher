using System;
using UnityEngine;


public class SkillContext
{
    public Transform Transform { get; }

    public SkillContext(Transform transform)
    {
        Transform = transform != null
            ? transform
            : throw new ArgumentNullException(nameof(transform));
    }
}
