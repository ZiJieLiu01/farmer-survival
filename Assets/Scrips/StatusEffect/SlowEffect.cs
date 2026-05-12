using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "StatusEffects/SlowEffect")]
public class SlowEffect : StatusEffect
{
    [SerializeField] private float m_slowAmount = .5f;

    public override void ApplyEffect(GameObject target)
    {
        target.GetComponent<MovementController>()?.ModifySpeed(1 - m_slowAmount);
    }

    public override void RemoveEffect(GameObject target)
    {
        target.GetComponent<MovementController>()?.ModifySpeed(1 / (1 - m_slowAmount));
    }
}
