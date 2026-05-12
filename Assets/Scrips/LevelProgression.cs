using System;
using UnityEngine;

public class LevelProgression : SaveableMonoBehaviour
{
    [Header("Auto Bind")]
    [SerializeField, AutoBind] private Stats m_stats;

    [Header("Exp Setting")]
    [SerializeField] private int m_level = 1;           // Current level
    [SerializeField] private float m_exp = 0f;          // Current amount of exp
    [SerializeField] private float m_requiredExp = 10f; // Required exp for next level

    [Header("Text popup")]
    [SerializeField] GameObject m_textPopupPrefab;      // Use to show when it level up

    private readonly string kLevelupStr = "LVL UP!";    // Text to display when it level up
    private float m_baseRequiredExp = 10f;              // Default required exp amount
    private Transform m_transform;                      // Reference to transform

    public override string SavePath => "playerLevelProgression.json";

    // Read-only
    public float CurrExp => m_exp;
    public float RequiredExp => m_requiredExp;
    public int CurrLevel => m_level;

    protected override void OnObjectAwake()
    {
        base.OnObjectAwake();

        m_transform = transform;
    }

    public void AddExp(float exp)
    {
        m_exp += exp;

        if(m_exp >= m_requiredExp)
            LevelUp();
    }

    private void LevelUp()
    {
        while(m_exp >= m_requiredExp)
        {
            m_exp -= m_requiredExp;
            m_level++;

            // Required exp growth exponential
            //m_requiredExp = Mathf.RoundToInt(m_baseRequiredExp * Mathf.Pow(1.5f, m_level - 1));

            CalculateRequiredExp();

            // Add the stats
            ApplyStatGain();

            // Show level up text
            GameObject textPopupObject = Instantiate(m_textPopupPrefab, m_transform.position, Quaternion.identity);
            if (textPopupObject.TryGetComponent(out DamagePopup textPopupComp))
            {
                textPopupComp.Setup(kLevelupStr, UnityEngine.Color.green);
            }
        }
    }

    private void CalculateRequiredExp()
    {
        // Required exp growth linear
        m_requiredExp = m_level * m_baseRequiredExp;
    }

    private void ApplyStatGain()
    {
        if (!m_stats)
            return;

        m_stats.ModifyStat(StatType.MaxHealth, additive: 5);
        m_stats.ModifyStat(StatType.Attack, additive: 1);
        m_stats.ModifyStat(StatType.Defence, additive: 1);

        float currentHealth = m_stats[StatType.CurrentHealth];
        m_stats[StatType.CurrentHealth] = currentHealth + 5f;
    }

    //////////////////////////////////////////////////////////////////
    // ISaveable
    //////////////////////////////////////////////////////////////////
    
    public override void OnSave()
    {
        LevelData data = new()
        {
            level = m_level,
            exp = m_exp,
        };


        SaveManager.SaveToFile(SavePath, data);
    }

    public override void OnLoad()
    {
        LevelData data = SaveManager.LoadFromFile<LevelData>(SavePath);
        if (data != null)
        {
            m_level = data.level;
            m_exp = data.exp;
            CalculateRequiredExp();
        }
    }

}

[System.Serializable]
public class LevelData       // Use for saving/loading
{
    public int level;
    public float exp;
}