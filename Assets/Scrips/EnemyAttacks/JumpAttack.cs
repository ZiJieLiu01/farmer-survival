using UnityEngine;

[CreateAssetMenu(menuName = "Enemy Attack/Jump Attack")]
public class JumpAttack : EnemyAttack
{
    [Header("Jump Setting")]
    public float jumpHeight = 1;

    [Header("Damage Indicator")]
    public GameObject damageIndicatorPrefab;    // Use to instantiate and deal damage
    public float damageRadius = 1f;             // Radius for the indicator
    public float delayAttackLand = 1f;          // Delay for when the attack lands from execute

    [HideInInspector] public Vector2 indicatorOffset = new Vector2(0f, -.5f);

    public override void ExecuteAttack(Transform attacker, Transform target)
    {
        if(attacker.gameObject.TryGetComponent(out Jumper jumperComp))
        {
            // Start Jump
            jumperComp.Jump(attacker.position, target.position, jumpHeight, delayAttackLand, () =>
            {
                OnAttackFinish?.Invoke();
            });
        }
        else
        {
            Debug.LogWarning($"{attacker.name} is performing JumpAttack w/o Jumper Component");
        }

        // Start the damage indicator
        GameObject indicatorObejct = Instantiate(damageIndicatorPrefab, target.position, Quaternion.identity);
        if (indicatorObejct.TryGetComponent(out DamageIndicator indicatorComp))
        {
            indicatorComp.StartIndicator(damageRadius, delayAttackLand, baseDamage * GameManager.GameDifficulty);
        }
    }
}
