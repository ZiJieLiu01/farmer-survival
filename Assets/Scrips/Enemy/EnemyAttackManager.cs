using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyAttackManager : MonoBehaviour
{
    [SerializeField] private List<EnemyAttackComponent> m_attacks;
    [SerializeField] private float m_globalAttackDownTime = 3f;

    private bool m_isAttacking = false;
    private Enemy m_enemyComp;

    private void Awake()
    {
        if(!TryGetComponent(out m_enemyComp))
            Debug.LogError($"{gameObject.name} does not have an Enemy component!");
    }

    // Update is called once per frame
    void Update()
    {
        if (m_enemyComp == null)
            return; // No Enemy Component (No Target)

        if (m_isAttacking)
            return; // An Attack is happening

        foreach(var attack in m_attacks)
        {
            if(attack.CanAttack && m_enemyComp.TargetTransform)
            {
                StartCoroutine(PerformAttackRoutine(attack));
                return;  // Stop checking after starting an attack
            }
        }
    }

    private IEnumerator PerformAttackRoutine(EnemyAttackComponent attack)
    {
        m_isAttacking = true;   // Prevent other attacks from happening

        attack.PerformAttack(m_enemyComp.TargetTransform.position);
        yield return new WaitUntil(() => !attack.IsAttacking); // Wait for attack to finish

        // Wait before allowing another attack
        yield return new WaitForSeconds(m_globalAttackDownTime);

        m_isAttacking = false;  // Allow to attack
    }

    public void ChangePhases(int phase)
    {
        Debug.Log($"{gameObject.name} is changing to {phase + 1} phase");

        foreach (var attack in m_attacks)
        {
            attack.ChangePhase(phase);
        }
    }
}
