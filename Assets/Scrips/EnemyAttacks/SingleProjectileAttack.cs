using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Enemy Attack/Projectile/Single Projectile")]
public class SingleProjectileAttack : ProjectileAttack
{
    public override void ExecuteAttack(Transform attacker, Transform target)
    {
        Vector2 direction = (target.position - attacker.position).normalized;
        FireProjectile(attacker.position, direction);
        OnAttackFinish?.Invoke();
    }
}
