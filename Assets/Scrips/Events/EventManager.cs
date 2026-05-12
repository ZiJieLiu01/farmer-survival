using System.Collections.Generic;
using System;

public static class EventManager
{
    // Dictionary to hold event listeners based on event keys
    private static readonly Dictionary<EventKey, Action> m_eventDictionary = new();

    /// <summary>
    /// Subscribe to an event
    /// </summary>
    public static void Subscribe(EventKey eventKey, Action listener)
    {
        if (m_eventDictionary.ContainsKey(eventKey))
            m_eventDictionary[eventKey] += listener;      // Add listener to the existing event
        else
            m_eventDictionary[eventKey] = listener;       // Create new event entry
    }

    /// <summary>
    /// Unsubscribe from an event
    /// </summary>
    public static void Unsubscribe(EventKey eventKey, Action listener)
    {
        if (m_eventDictionary.ContainsKey(eventKey))
            m_eventDictionary[eventKey] -= listener;      // Remove listener from event

        // If no listeners are left, remove the event from the dictionary
/*        if (m_eventDictionary[eventKey] == null)
            m_eventDictionary.Remove(eventKey);*/
    }

    /// <summary>
    /// Trigger the event
    /// </summary>
    public static void TriggerEvent(EventKey eventKey)
    {
        if (m_eventDictionary.ContainsKey(eventKey))
            m_eventDictionary[eventKey]?.Invoke();        // Invoke all listeners for the event
    }
}
