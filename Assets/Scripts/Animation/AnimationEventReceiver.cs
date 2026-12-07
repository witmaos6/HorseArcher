using System;
using System.Collections.Generic;
using UnityEngine;

public class AnimationEventReceiver : MonoBehaviour
{
    private readonly Dictionary<string, Action> handlers = new();

    public void Subscribe(string eventName,¡¡Action handler)
    {
        if (!handlers.ContainsKey(eventName))
            handlers[eventName] = null;

        handlers[eventName] += handler;
    }

    public void Unsubscribe(string eventName,¡¡Action handler)
    {
        if (!handlers.ContainsKey(eventName))
            return;

        handlers[eventName] -= handler;

        if (handlers[eventName] == null)
            handlers.Remove(eventName);
    }

    public void RaiseEvent(string eventName)
    {
        if (handlers.TryGetValue(eventName, out Action handler))
            handler?.Invoke();
    }
}