using System;
using UnityEngine;

public sealed class TransformProvider : MonoBehaviour
{
    [SerializeField] private TransformRequestEvent requestEvent;

    private Func<Transform> provider;

    private void Awake()
    {
        provider = GetTransform;
    }

    private void OnEnable()
    {
        GameEventManager.Subscribe<Transform>(requestEvent, provider);
    }

    private void OnDisable()
    {
        GameEventManager.Unsubscribe<Transform>(requestEvent, provider);
    }

    private Transform GetTransform()
    {
        return transform;
    }
}