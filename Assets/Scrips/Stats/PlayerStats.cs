using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerStats : Stats
{
    public override string SavePath => "playerStats.json";

    public override void OnSave()
    {
        PlayerStatsData data = new();

        for (int i = 0; i < (int)StatType.Count; i++)
        {
            data.stats[i] = m_runtimeStats[i];
        }

        SaveManager.SaveToFile(SavePath, data);
    }

    public override void OnLoad()
    {
        PlayerStatsData data = SaveManager.LoadFromFile<PlayerStatsData>(SavePath);
        if (data != null)
        {
            for (int i = 0; i < (int)StatType.Count; i++)
            {
                m_runtimeStats[i] = data.stats[i];
            }
        }
    }
}

[System.Serializable]
public class PlayerStatsData      // Use for save/load
{
    public StatValue[] stats = new StatValue[(int)StatType.Count];
}
