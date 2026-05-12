using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LevelProgressionUI : MonoBehaviour
{
    [Header("Auto Bind")]
    [SerializeField, AutoBind] private TextMeshProUGUI m_currentLevelText;
    [SerializeField, AutoBind] private LevelProgression m_levelProgression;

    [Header("Assign In Inspector")]
    [SerializeField] private Image m_currentExpImage;
    private string GetLevelString(int level) => $"Lv. {level}";

    private void Update()
    {
        UpdateExpUI();
        UpdateLevelUI();
    }

    private void UpdateExpUI()
    {
        float expPercentage = m_levelProgression.CurrExp / m_levelProgression.RequiredExp;
        m_currentExpImage.fillAmount = expPercentage;
    }

    private void UpdateLevelUI()
    {
        m_currentLevelText.text = GetLevelString(m_levelProgression.CurrLevel);
    }
}
