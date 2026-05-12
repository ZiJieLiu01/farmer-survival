using UnityEngine;

public abstract class ProjectileAttack : EnemyAttack
{
    [Header("Projectile Settings")]
    public GameObject projectilePrefab;
    public float projectileSpeed = 10f;
    public int projectileCount = 1;

    [HideInInspector] public string ownerTag = "Enemy";

    protected void FireProjectile(Vector2 position, Vector2 direction)
    {
        Quaternion rotation = Quaternion.LookRotation(Vector3.forward, direction);
        GameObject proj = Instantiate(projectilePrefab, position, rotation);

        if (proj.TryGetComponent(out Projectile projectileComp))
        {
            projectileComp.SetBaseDamage(baseDamage);
            projectileComp.SetOwnerTag(ownerTag);
            projectileComp.SetProjectileSpeed(projectileSpeed);
        }
    }

    protected Vector2 RotateVector(Vector2 v, float degrees)
    {
        float rad = degrees * Mathf.Deg2Rad;
        float cos = Mathf.Cos(rad);
        float sin = Mathf.Sin(rad);
        return new Vector2(v.x * cos - v.y * sin, v.x * sin + v.y * cos).normalized;
    }

    protected Vector2 AngleToDirection(float degrees)
    {
        float rad = degrees * Mathf.Deg2Rad;
        return new Vector2(Mathf.Cos(rad), Mathf.Sin(rad)).normalized;
    }
}