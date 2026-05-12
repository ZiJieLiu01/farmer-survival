using UnityEngine;

[System.Serializable]
public class EnemyAttackInstance
{
    private EnemyAttack m_attack;
    private float m_cooldownTimer;
    private bool m_canTickCooldown = true;

    public EnemyAttackInstance(EnemyAttack attack)
    {
        m_attack = attack;
        m_cooldownTimer = attack.cooldown;

        attack.OnAttackFinish += StartCooldown;
    }

    public bool IsInCooldown => m_cooldownTimer > 0f;

    public void TickCooldown(float deltaTime)
    {
        if(m_cooldownTimer > 0f && m_canTickCooldown)
            m_cooldownTimer -= deltaTime;
    }

    public bool IsInRange(float distance)
    {
        return distance <= m_attack.attackRange;
    }

    public void Execute(Transform attacker, Transform target)
    {
        m_attack.ExecuteAttack(attacker, target);
        m_cooldownTimer = m_attack.cooldown;
        m_canTickCooldown = false;
    }

    private void StartCooldown()
    {
        m_canTickCooldown = true;
    }
}
