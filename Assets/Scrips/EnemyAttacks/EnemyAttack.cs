using System;
using UnityEngine;

public abstract class EnemyAttack : ScriptableObject
{
    [Header("Base Setting")]
    public string attackName;                       // Name for the attack
    public float attackRange = 10f;                 // Distance for when can this attack be execute
    public float cooldown = 2f;                     // Time between this attack can be execute
    public int baseDamage = 1;                      // Damage it is going to deal

    [HideInInspector] public Action OnAttackFinish; // Use for chain attacks

    // Takes in attacker and currPos to prevent the use of gameObject.transform
    public abstract void ExecuteAttack(Transform attacker, Transform target);
}
