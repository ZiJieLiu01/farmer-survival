using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnMinionAttackComponent : EnemyAttackComponent
{
    [SerializeField] private GameObject[] m_typeOfMinions;
    [SerializeField] private int m_spawnCount = 3;
    [SerializeField] private float m_radiusOut = 20f;

    private Transform m_transform;
    private Enemy m_enemyComp;
    private readonly string kGroundMask = "Ground";

    private void Awake()
    {
        m_transform = transform;
        m_enemyComp = GetComponent<Enemy>();
    }

    public override void PerformAttack(Vector3 position)
    {
        if(m_typeOfMinions.Length == 0)
        {
            Debug.LogWarning($"{gameObject.name} has no minion to spawn!");
            return;
        }

        for(int i = 0; i < m_spawnCount; i++)
            SpawnOneMinion();

        StartCooldown();
    }

    private void SpawnOneMinion()
    {
        const int maxAttempts = 10;
        bool validPositionFound = false;
        Vector2 spawnPosition = Vector2.zero;

        for(int i = 0; i < maxAttempts; i++)
        {
            // Generate a random point within the spawn radius
            Vector2 randomOffset = Random.insideUnitCircle * m_radiusOut;
            spawnPosition = (Vector2)m_transform.position + randomOffset;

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

        if(!validPositionFound)
            spawnPosition = m_transform.position;

        GameObject minionPrefab = m_typeOfMinions[Random.Range(0, m_typeOfMinions.Length)];
        GameObject newMinion = Instantiate(minionPrefab, spawnPosition, Quaternion.identity, m_transform.parent);
        if(m_enemyComp)
            newMinion.GetComponent<Enemy>()?.SetTarget(m_enemyComp.TargetTransform);

        // Remove DropTableComp so that it does not drop loot when killed
        if (newMinion.TryGetComponent(out DropTableComponent dropTableComp))
            Destroy(dropTableComp);     // Can't set enable to false because it is a called function
    }
}
