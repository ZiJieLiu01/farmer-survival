using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HealthPotion : Potion
{
    [SerializeField] private int m_healAmount = 3;

    protected override void ApplyPotionEffect()
    {
        if (m_itemOwner.TryGetComponent(out HealthController healthComp))
            healthComp.Heal(m_healAmount);
    }
}
