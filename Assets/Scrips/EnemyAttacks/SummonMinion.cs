using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Enemy Attack/Summon Minion")]
public class SummonMinion : EnemyAttack
{
    [Header("Minions")]
    public List<GameObject> minionPrefabs = new();  // Spawn minion from this list
    public int m_spawnCount = 3;                    // Amount of minions to spawn each time
    public float m_radiusOut = 20f;                 // Max distance that can be spawn

    [HideInInspector] public readonly string kGroundMask = "Ground";

    public override void ExecuteAttack(Transform attacker, Transform target)
    {
        for (int i = 0; i < m_spawnCount; i++)
            SpawnOneMinion(attacker, target);

        OnAttackFinish?.Invoke();
    }

    private void SpawnOneMinion(Transform attacker, Transform target)
    {
        // Try get target from attacker
        if(attacker.TryGetComponent(out Enemy enemyComp))
        {
            target = enemyComp.TargetTransform;
        }

        const int maxAttempts = 10;
        bool validPositionFound = false;
        Vector2 spawnPosition = Vector2.zero;

        for (int i = 0; i < maxAttempts; i++)
        {
            // Generate a random point within the spawn radius
            Vector2 randomOffset = Random.insideUnitCircle * m_radiusOut;
            spawnPosition = (Vector2)attacker.position + randomOffset;

            // Check if this position overlaps with ground
            Collider2D groundCollider = Physics2D.OverlapPoint(
                spawnPosition,
                LayerMask.GetMask(kGroundMask)
            );

            if (groundCollider != null)
            {
                validPositionFound = true;
                break;
            }
        }

        if (!validPositionFound)
            spawnPosition = attacker.position;

        GameObject minionPrefab = minionPrefabs[Random.Range(0, minionPrefabs.Count)];
        GameObject newMinion = Instantiate(minionPrefab, spawnPosition, Quaternion.identity, attacker.transform.parent);
        if (newMinion.TryGetComponent(out Enemy minionEnemyComp))
        {
            minionEnemyComp.SetTarget(target);
            minionEnemyComp.SetGiveExpOnDeath(false);
        }
            

        // Remove DropTableComp so that it does not drop loot when killed
        if (newMinion.TryGetComponent(out DropTableComponent dropTableComp))
            Destroy(dropTableComp);     // Can't set enable to false because it is a called function
    }
}
