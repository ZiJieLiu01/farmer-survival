using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public struct PhaseChange
{
    public float healthPercent;
    public int whichPhase;
}

public class BossAIController : Enemy
{
    [Header("Phase Change")]
    [SerializeField] List<PhaseChange> m_phaseChange;

    protected override void Update()
    {
        base.Update();

        // FOR NOW ! ! !
        m_rb2D.velocity = Vector2.zero;

        for (int i = m_phaseChange.Count - 1; i >= 0; i--)
        {
            var phase = m_phaseChange[i];
            if (m_healthComponent.GetCurrHealthPerc() < phase.healthPercent)
            {
                ChangePhases(phase.whichPhase);
                m_phaseChange.RemoveAt(i);
            }
        }
    }

    protected void ChangePhases(int phase)
    {
        if(TryGetComponent(out EnemyAttackManager attackManager))
        {
            attackManager.ChangePhases(phase);
        }
    }
}
