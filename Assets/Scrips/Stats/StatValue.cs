using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class StatValue
{
    public float baseValue;
    public float additiveBonus = 0f;
    public float multiplierBonus = 1f;

    public float Value
    {
        get
        {
            return (baseValue + additiveBonus) * multiplierBonus;
        }
        set
        {
            baseValue = value;
        }
    }

    public StatValue(float value)
    {
        baseValue = value;
        additiveBonus = 0f;
        multiplierBonus = 1f;
    }

    public void ClearModifiers()
    {
        additiveBonus = 0;
        multiplierBonus = 1f;
    }
}
