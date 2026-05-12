using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Enemy Attack/ChainAttack")]
public class ChainAttack : EnemyAttack
{
    public List<EnemyAttack> attacks;     // List of attack to do in order

    public override void ExecuteAttack(Transform attacker, Transform target)
    {
        if(attacks == null || attacks.Count == 0)
        {
            OnAttackFinish?.Invoke();
            return;
        }

        // Get attacker's transform and target's transform
        Transform attackerTransform = attacker.transform;

        // Start the attacks
        ExecuteChainAttack(0, attacker, target);
    }

    // Recursion
    private void ExecuteChainAttack(int index, Transform attacker, Transform target)
    {
        // Stop when all attacks have executed
        if(index >= attacks.Count)
        {
            OnAttackFinish?.Invoke();
            return;
        }

        // Set up listener
        EnemyAttack currAttack = attacks[index];
        currAttack.OnAttackFinish += StartNextAttack;

        // Execute the current attack
        currAttack.ExecuteAttack(attacker, target);

        void StartNextAttack()
        {
            currAttack.OnAttackFinish -= StartNextAttack;
            ExecuteChainAttack(index + 1, attacker, target);
        }
    }
}
