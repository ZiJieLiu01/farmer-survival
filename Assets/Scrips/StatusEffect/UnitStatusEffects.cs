using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.InteropServices.WindowsRuntime;
using UnityEngine;

[Serializable]
public class EffectAndDuration
{
    [SerializeField] private StatusEffect m_effect;
    [SerializeField] private float m_duration;

    public EffectAndDuration(StatusEffect effect, float duration)
    {
        m_effect = effect;
        m_duration = duration;
    }

    public string GetEffectName() { return m_effect.GetEffectName(); }
    public void RemoveEffect(GameObject gameObject) { m_effect.RemoveEffect(gameObject); }
    public float GetDuration() { return m_duration; }
    public void SetDuration(float duration) { m_duration = duration;}

    public bool Update()
    {
        m_effect.Update();

        m_duration -= Time.deltaTime;
        if (m_duration < 0)
            return false;   // Effect is over

        return true;        // Effect is still going
    }
}

public class UnitStatusEffects : MonoBehaviour
{
    [SerializeField] private List<EffectAndDuration> m_activeStatusEffect;

    private void Update()
    {
        // Going backwards so that when removing,
        // it won't mess with the index 
        for(int i = m_activeStatusEffect.Count - 1; i >= 0; i--)
        {
            var effect = m_activeStatusEffect[i];
            if (effect != null && !effect.Update())
            {
                // Duration is over
                m_activeStatusEffect[i].RemoveEffect(gameObject);
                m_activeStatusEffect.RemoveAt(i);
            }
        }
    }

    public void AddStatusEffect(StatusEffect newStatusEffect)
    {
        // Check if already have the status effect
        foreach (var activeEffect in m_activeStatusEffect)
        {
            if (activeEffect.GetEffectName() == newStatusEffect.GetEffectName())
            {
                if (activeEffect.GetDuration() < newStatusEffect.GetStartDuration())
                    activeEffect.SetDuration(newStatusEffect.GetStartDuration()); 

                return;
            }
        }

        // Apply New Status effect
        m_activeStatusEffect.Add(new EffectAndDuration(newStatusEffect, newStatusEffect.GetStartDuration()));
        newStatusEffect.ApplyEffect(gameObject);
    }
}
