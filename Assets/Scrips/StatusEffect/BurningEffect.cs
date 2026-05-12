using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "StatusEffects/BurningEffect")]
public class BurningEffect : StatusEffect
{
    [SerializeField] private float m_damageEachTime = 1f;
    [SerializeField] private float m_timeBtwDamage = 1f;

    private float m_timer = 0f;
    private IDamageable m_target;

    public override void Update()
    {
        m_timer += Time.deltaTime;
        if(m_timer >= m_timeBtwDamage)
        {
            m_timer -= m_timeBtwDamage;
            m_target.Damage(m_damageEachTime);
        }
    }

    public override void ApplyEffect(GameObject target)
    {
        m_target = target.GetComponent<IDamageable>();
    }
}
