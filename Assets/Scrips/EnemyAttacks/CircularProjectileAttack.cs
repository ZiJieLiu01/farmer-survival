using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Enemy Attack/Projectile/Circular Projectile")]
public class CircularProjectileAttack : ProjectileAttack
{
    public override void ExecuteAttack(Transform attacker, Transform target)
    {
        if(projectileCount > 0)
        {
            float angle = 360 / projectileCount;
            for (int i = 0; i < projectileCount; i++)
            {
                Vector2 dir = AngleToDirection(angle * i);
                FireProjectile(attacker.position, dir);
            }
        }

        OnAttackFinish?.Invoke();
    }
}
