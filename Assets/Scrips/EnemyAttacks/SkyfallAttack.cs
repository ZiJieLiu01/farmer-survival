using UnityEngine;

[CreateAssetMenu(menuName = "Enemy Attack/Skyfall Attack")]
public class SkyfallAttack : EnemyAttack
{
    [Header("Damage Indicator")]
    public GameObject damageIndicatorPrefab;    // Use to instantiate and deal damage
    public float radius = 1f;                   // Radius for the indicator
    public float delayAttackLand = 1f;          // Delay for when the attack lands from execute

    [HideInInspector] public Vector2 posOffset = new Vector2(0f, -.5f);

    public override void ExecuteAttack(Transform attacker, Transform target)
    {
        // Create the damage indicator
        GameObject indicatorObejct = Instantiate(damageIndicatorPrefab, 
            (Vector2)target.position + posOffset, Quaternion.identity);

        if(indicatorObejct.TryGetComponent(out DamageIndicator indicatorComp))
        {
            indicatorComp.StartIndicator(radius, delayAttackLand, baseDamage * GameManager.GameDifficulty);
        }

        OnAttackFinish?.Invoke();
    }
}
