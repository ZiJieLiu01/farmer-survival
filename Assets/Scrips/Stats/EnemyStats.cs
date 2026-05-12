using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyStats : Stats
{
    protected override void Start()
    {
        ApplyDifficultyMultiplier();

        EventManager.Subscribe(GameEventKeys.OnLoad, () =>      // Load the correct difficulty
        {
            ApplyDifficultyMultiplier();
        });
    }

    private void ApplyDifficultyMultiplier()
    {
        if (m_startingStats != null)
        {
            foreach (var stat in m_startingStats.statList)
            {
                StatValue statValue = new(stat.baseValue);

                if(stat.type != StatType.CurrentHealth) // Never modify currenthealth beside the base value
                    statValue.multiplierBonus = GameManager.GameDifficulty;

                m_runtimeStats[(int)stat.type] = statValue;
            }

            // Now sync up the current health to max health
            m_runtimeStats[(int)StatType.CurrentHealth].Value = 
                m_runtimeStats[(int)StatType.MaxHealth].Value;
        }
    }
}
