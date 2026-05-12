using TMPro;
using UnityEngine;

public class CurrencyManager : SaveableMonoBehaviour
{
    [SerializeField] private int m_coins = 0;
    [SerializeField] TextMeshProUGUI m_textMeshUI;

    private int m_previousCoins;

    // Read-only
    public int Coins => m_coins;

    public override string SavePath => "currencyData.json";

    private void Update()
    {
        if(m_previousCoins != m_coins)
        {
            // Update coin UI
            m_textMeshUI.text = m_coins.ToString();
            m_previousCoins = m_coins;
        }
        
    }

    public void AddCoins(int coins) 
    { 
        m_coins += coins; 
    }

    public void SpendCoins(int coins) 
    {
        if (CanAfford(coins))
            m_coins -= coins;
    }

    public bool CanAfford(int coins) { return m_coins >= coins; }


    //////////////////////////////////////////////////////////////////
    // ISaveable
    //////////////////////////////////////////////////////////////////
    
    public override void OnSave()
    {
        CurrencyData data = new() { coins = m_coins };
        SaveManager.SaveToFile(SavePath, data);
    }

    public override void OnLoad()
    {
        CurrencyData data = SaveManager.LoadFromFile<CurrencyData>(SavePath);
        if(data != null)
        {
            m_coins = data.coins;
        }
    }
}

[System.Serializable]
public class CurrencyData       // Use for saving/loading
{
    public int coins;
}