using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Stats/Stats Data")]
public class StatsData : ScriptableObject
{
    public List<StatTypeValuePair> statList;

    [System.Serializable]
    public struct StatTypeValuePair
    {
        public StatType type;
        public float baseValue;
    }
}
