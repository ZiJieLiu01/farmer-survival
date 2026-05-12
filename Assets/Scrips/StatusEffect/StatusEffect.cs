using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public abstract class StatusEffect : ScriptableObject
{
    [SerializeField] protected string m_effectName = "Default Effect";
    [SerializeField] protected float m_startDuration = 3f;

    // Getters
    public float GetStartDuration() { return m_startDuration; }
    public string GetEffectName() { return m_effectName; }

    public abstract void ApplyEffect(GameObject target);
    public virtual void RemoveEffect(GameObject target) { }

    public virtual void Update() { }
}
