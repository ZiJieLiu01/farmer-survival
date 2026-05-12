using UnityEngine;

public class Potion : Item
{
    private PotionConfig m_potionConfig;

    protected override void Awake()
    {
        base.Awake();

        m_potionConfig = m_itemConfig as PotionConfig;
        if (m_potionConfig == null)
            Debug.LogError($"{gameObject.name}'s has the wrong type of config!");
    }

    public override void Use()
    {
        ApplyPotionEffect();
        Destroy(gameObject);
    }

    protected virtual void ApplyPotionEffect()
    {
        if(m_itemOwner != null && m_itemOwner.TryGetComponent(out UnitStatusEffects unitSE))
        {
            unitSE.AddStatusEffect(m_potionConfig.potionEffect);
        }
    }
}
