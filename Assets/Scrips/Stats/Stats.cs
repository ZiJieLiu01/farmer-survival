using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

public class Stats : SaveableMonoBehaviour
{
    [Header("Starting Stats")]
    [SerializeField] protected StatsData m_startingStats;

    [Header("Runtime Stats")]
    [SerializeField] protected StatValue[] m_runtimeStats = new StatValue[(int)StatType.Count];

    // No implementation for default stats (should be implemented in PlayerStats)
    public override string SavePath => throw new System.NotImplementedException();

    protected virtual void Start()
    {
        if(m_startingStats != null)
        {
            foreach(var stat in m_startingStats.statList)
            {
                m_runtimeStats[(int)stat.type] = new StatValue(stat.baseValue);
            }
        }
    }

    public float GetStat(StatType type)
    {
        return m_runtimeStats[(int)type]?.Value ?? 0f;
    }

    public float this[StatType type]
    {
        get => GetStat(type);
        set
        {
            if (m_runtimeStats[(int)type] == null)
                m_runtimeStats[(int)type] = new StatValue(value);
            else
                m_runtimeStats[(int)type].Value = value;
        }
    }

    public void ModifyStat(StatType type, float additive = 0, float multiplier = 1)
    {
        if (m_runtimeStats[(int)type] == null)
        {
            Debug.LogError("Modifying Uninitialize Stat Type!");
            return;
        }

        m_runtimeStats[(int)type].additiveBonus += additive;
        m_runtimeStats[(int)type].multiplierBonus = multiplier;
    }

    public string GetStatsDisplay()
    {
        StringBuilder sb = new();

        for (int i = 0; i < (int)StatType.Count; i++)
        {
            StatType statType = (StatType)i;

            // Skip stats that I don't want to show
            if (statType == StatType.CurrentHealth || statType == StatType.MaxHealth)
                continue;

            float value = this[statType];
            sb.AppendLine($"{statType}: {value:F0}");
        }

        return sb.ToString();
    }

    public override void OnLoad() { }   // This should be implemented on PlayerStats only
    public override void OnSave() { }   // This should be implemented on PlayerStats only
}