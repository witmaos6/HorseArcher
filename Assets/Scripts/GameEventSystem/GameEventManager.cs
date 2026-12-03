using System;
using System.Collections.Generic;
using UnityEngine;

public static class GameEventManager
{
    private static readonly Dictionary<ScriptableObject, Delegate> payloadHandlers = new();

    // 반환값 있는 요청 이벤트

    public static void Subscribe<T>(RequestGameEvent<T> topic, Func<T> handler)
    {
        if (topic == null || handler == null)
            return;

        if (payloadHandlers.ContainsKey(topic))
        {
            Debug.LogError($"이미 Provider가 등록된 Event입니다: {topic.name}");
            return;
        }

        payloadHandlers.Add(topic, handler);
    }

    public static void Unsubscribe<T>(RequestGameEvent<T> topic, Func<T> handler)
    {
        if (topic == null || handler == null ||
            !payloadHandlers.TryGetValue(topic, out Delegate current))
        {
            return;
        }

        if (current == (Delegate)handler)
            payloadHandlers.Remove(topic);
    }

    public static bool Raise<T>(RequestGameEvent<T> topic, out T value)
    {
        value = default;

        if (topic == null ||
            !payloadHandlers.TryGetValue(topic, out Delegate handler) ||
            handler is not Func<T> provider)
        {
            return false;
        }

        value = provider.Invoke();
        return true;
    }

    // 반환값 없는 payload 이벤트

    //public static void Subscribe<T>(ScriptableObject topic, Action<T> handler)
    //{
    //    if (topic == null || handler == null)
    //        return;

    //    if (!payloadHandlers.ContainsKey(topic))
    //        payloadHandlers[topic] = null;

    //    payloadHandlers[topic] =
    //        Delegate.Combine(payloadHandlers[topic], handler);
    //}

    //public static void Unsubscribe<T>(ScriptableObject topic, Action<T> handler)
    //{
    //    if (topic == null ||
    //        handler == null ||
    //        !payloadHandlers.ContainsKey(topic))
    //    {
    //        return;
    //    }

    //    Delegate updated = Delegate.Remove(payloadHandlers[topic], handler);

    //    if (updated == null)
    //        payloadHandlers.Remove(topic);
    //    else
    //        payloadHandlers[topic] = updated;
    //}

    //public static void Raise<T>(ScriptableObject topic, T payload)
    //{
    //    if (topic == null)
    //        return;

    //    if (payloadHandlers.TryGetValue(topic, out Delegate handler))
    //        (handler as Action<T>)?.Invoke(payload);
    //}

#if UNITY_EDITOR
    [UnityEditor.InitializeOnEnterPlayMode]
    private static void OnEnterPlayMode()
    {
        payloadHandlers.Clear();
    }
#endif
}