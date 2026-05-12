using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class StatsUI : MonoBehaviour
{
    [Header("Auto Bind")]
    [SerializeField, AutoBind] private TextMeshProUGUI m_text;
    [SerializeField, AutoBind] private Stats m_stats;

    private void Update()
    {
        m_text.text = m_stats.GetStatsDisplay();
    }
}
