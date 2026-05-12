using UnityEngine;

/// <summary>
/// Controls all health related stuff
/// </summary>
[RequireComponent(typeof(Stats))]
public class HealthController  : MonoBehaviour, IDamageable
{
    private static GameObject s_textPopupPrefab;
    private static readonly string s_kTextPopupPath = "UI/TextPopup";

    [Header("Auto Bind")]
    [SerializeField, AutoBind] private Stats m_stats;

    [Header("Damage Popup Setup")]
    [SerializeField] private bool m_spawnDamagePopup = true;
    [SerializeField] private Color m_color = Color.white;

    [Header("Can Be Damaged")]
    [SerializeField] private bool m_isDamageable = true;

    [Header("IFrame")]
    [SerializeField] private bool m_iFrameOnHit = false;
    [SerializeField] private float m_iFrameDuration = .5f;

    private Transform m_transform;
    private TargetableState m_targetableState;

    // Read-only
    public float CurrHealth => m_stats[StatType.CurrentHealth];
    public float MaxHealth => m_stats[StatType.MaxHealth];

    private void Awake()
    {
        m_transform = transform;
        m_targetableState = GetComponent<TargetableState>();    // Could be null

        if(s_textPopupPrefab == null)
            s_textPopupPrefab = Resources.Load<GameObject>(s_kTextPopupPath);
    }

    public float GetCurrHealthPerc() 
    {
        return CurrHealth / MaxHealth * 100;
    }

    public void FullHeal()
    {
        m_stats[StatType.CurrentHealth] = m_stats[StatType.MaxHealth];
    }

    public void Heal(float healAmount)
    {
        m_stats[StatType.CurrentHealth] += healAmount;

        // Clamp value
        if (m_stats[StatType.CurrentHealth] > m_stats[StatType.MaxHealth])
            m_stats[StatType.CurrentHealth] = m_stats[StatType.MaxHealth];
    }

    public void Damage(float damageTaken)
    {
        // Calculate damage
        float actualDamage = CombatUtils.CalculateDamage(damageTaken, m_stats[StatType.Defence]);
        actualDamage = Mathf.Ceil(actualDamage);        // Round up 

        // Takes damage
        if (m_isDamageable)
            m_stats[StatType.CurrentHealth] -= actualDamage;

        // Spawn Popup
        if (s_textPopupPrefab && m_spawnDamagePopup)
        {
            GameObject newDamagePopup = Instantiate(s_textPopupPrefab, m_transform.position,
                Quaternion.identity);

            if (newDamagePopup.TryGetComponent(out DamagePopup damagePopupComp))
            {
                damagePopupComp.Setup(actualDamage, m_color);
            }
        }

        // Give IFrame if is set
        if(m_targetableState && m_iFrameOnHit)
        {
            StartCoroutine(m_targetableState.SetUntargetableRoutine(m_iFrameDuration));
        }
    }
}
