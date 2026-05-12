using System.Collections.Generic;
using UnityEngine;

public class EnemyAttacksManager : MonoBehaviour
{
    [SerializeField, AutoBind] private Enemy m_attacker;
    [SerializeField] private List<EnemyAttack> m_attacks;       // Set in inspector

    private List<EnemyAttackInstance> m_runtimeAttacks = new(); // Clone m_attacks on start to use
    private Transform m_transform;

    private void Awake()
    {
        m_transform = transform;
    }

    private void Start()
    {
        foreach (var attack in m_attacks)
        {
            m_runtimeAttacks.Add(new EnemyAttackInstance(attack));
        }
    }

    private void Update()
    {
        Transform targetTransform = m_attacker.TargetTransform;

        if (GameManager.IsGamePaused || !targetTransform || !m_attacker.IsAlive)
            return;

        // Calculate the distance
        Vector2 currPos = transform.position;
        Vector2 targetPos = targetTransform.position;
        float distance = Vector2.Distance(currPos, targetPos);

        foreach(var instance in m_runtimeAttacks)
        {
            instance.TickCooldown(Time.deltaTime);

            if(!instance.IsInCooldown && instance.IsInRange(distance))
            {
                instance.Execute(m_transform, targetTransform);
                break;
            }
        }
    }
}
