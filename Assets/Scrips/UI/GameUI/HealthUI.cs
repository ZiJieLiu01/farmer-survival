using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HealthUI : MonoBehaviour
{
    [Header("Assign In Inspector")]
    [SerializeField, AutoBind] private HealthController m_healthComp;
    [SerializeField] private Canvas m_healthBarCanvas;
    [SerializeField] private Image m_healthBar;
    [SerializeField] private TextMeshProUGUI m_healthText;      // Can be null (not every health need text)

    [Header("Health Bar Setting")]
    [SerializeField] private bool m_showBarWhenFullHP = false;

    void Update()
    {
        // Get Health Amount from Health Component
        float currHealth = m_healthComp.CurrHealth;
        float maxHealth = m_healthComp.MaxHealth;

        //-------------------------------------------------
        // Not Show Health Bar When:
        //     - It is full health and m_showBarWhenFullHP
        //       is false
        //     - No longer alive
        //-------------------------------------------------
        bool isFullHealth = currHealth >= maxHealth;
        bool isAlive = currHealth > 0f;
        if (isFullHealth && !m_showBarWhenFullHP || !isAlive)
            m_healthBarCanvas.enabled = false;
        else
            m_healthBarCanvas.enabled = true;

        // Update the health bar image and text
        m_healthBar.fillAmount = m_healthComp.GetCurrHealthPerc() / 100;
        if(m_healthText)
            m_healthText.text = $"{currHealth} / {maxHealth}";
    }
}
