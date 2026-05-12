using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(EnemyAttackManager))]
public abstract class EnemyAttackComponent : MonoBehaviour
{
    [Header("Tracking")]
    [SerializeField] protected float m_cooldown = 3f;
    protected bool m_isAttacking = false;
    private float m_lastAttackTime = -Mathf.Infinity; // Track last attack time

    public bool CanAttack => Time.time >= m_lastAttackTime + m_cooldown;
    public bool IsAttacking => m_isAttacking;

    public abstract void PerformAttack(Vector3 position);

    protected void StartCooldown()
    {
        m_lastAttackTime = Time.time;
    }

    public virtual void ChangePhase(int phase) { }
}
