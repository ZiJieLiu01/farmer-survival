using System.Collections.Generic;
using UnityEngine;

public class EnemyAIController : Enemy
{
    protected override void Update()
    {
        base.Update();

        if (!m_isAlive)
            return;
    }
}