using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Enemy Attack/Projectile/Spread Projectile")]
public class SpreadProjectileAttack : ProjectileAttack
{
    [Header("Spread Setting")]
    public float spreadAngle = 15f;

    public override void ExecuteAttack(Transform attacker, Transform target)
    {
        Vector2 baseDir = (target.position - attacker.position).normalized;
        float halfSpread = spreadAngle * (projectileCount - 1) / 2;

        for (int i = 0; i < projectileCount; i++)
        {
            float angle = -halfSpread + i * spreadAngle;
            Vector2 dir = RotateVector(baseDir, angle);
            FireProjectile(attacker.position, dir);
        }

        OnAttackFinish?.Invoke();
    }
}
