using System;
using System.Collections.Generic;
using UnityEngine;

public static class KeybindManager
{
    private static readonly Dictionary<KeyCode, Action> m_keyDownActions = new();
    private static readonly Dictionary<KeyCode, Action> m_keyUpActions = new();

    // Subscribe to key down events
    public static void AddKeybind(KeyCode key, Action onKeyDown)
    {
        if (!m_keyDownActions.ContainsKey(key))
        {
            m_keyDownActions.Add(key, onKeyDown);
        }
    }

    // Subscribe to key up events
    public static void AddKeyRelease(KeyCode key, Action onKeyUp)
    {
        if (!m_keyUpActions.ContainsKey(key))
        {
            m_keyUpActions.Add(key, onKeyUp);
        }
    }

    // Remove key bindings
    public static void RemoveKeybind(KeyCode key)
    {
        m_keyDownActions.Remove(key);
    }

    public static void RemoveKeyRelease(KeyCode key)
    {
        m_keyUpActions.Remove(key);
    }

    // Update method to check for key presses and releases
    public static void Update()
    {
        foreach (var key in m_keyDownActions.Keys)
        {
            if (Input.GetKeyDown(key))
            {
                m_keyDownActions[key]?.Invoke();
            }
        }

        foreach (var key in m_keyUpActions.Keys)
        {
            if (Input.GetKeyUp(key))
            {
                m_keyUpActions[key]?.Invoke();
            }
        }
    }
}
