using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class CombatUtils
{
    public static float CalculateDamage(float baseDamageTaken, float defense)
    {
        float damage = baseDamageTaken * (10f / (10f + defense));
        return Mathf.Max(damage, 1f);
    }
}
