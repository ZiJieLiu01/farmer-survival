using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

public class LeapAttackComponent : EnemyAttackComponent
{
    [SerializeField] private int m_currPhaseIndex = 0;
    [SerializeField] private float m_leapTimer = 0f;

    [Header("Leap Attack")]
    [SerializeField] private List<LeapAttack> m_attackPhaseDatas;
    [SerializeField] private GameObject m_damageIndicatorPrefab;
    [SerializeField] private float m_indicatorScale = 5f;
    [SerializeField] private Transform m_enemyTransform;

    private Transform m_transform;
    private Stats m_stats;
    private string m_iframeLayerStr = "Undamageable";
    private int m_originalLayer;

    private void Awake()
    {
        if (!TryGetComponent(out m_stats))
            Debug.LogError($"{gameObject.name} does not have a Stats component!");

        m_transform = transform;

        m_originalLayer = gameObject.layer;
    }

    // Start is called before the first frame update
    private void Start()
    {
        if(m_attackPhaseDatas.Count > 0)
            m_cooldown = m_attackPhaseDatas[0].cooldown;
    }

    public override void PerformAttack(Vector3 attackPosition)
    {
        if (!CanAttack || m_isAttacking)
            return;     

        StartCoroutine(ExecuteLeapAttack(attackPosition));
    }

    private IEnumerator ExecuteLeapAttack(Vector3 attackPosition)
    {
        m_leapTimer = 0f;               // Reset the leap timer
        m_isAttacking = true;           // It is now attacking
        gameObject.layer = LayerMask.NameToLayer(m_iframeLayerStr);

        // Getting the current phase of leap attack
        LeapAttack leapAttack = m_attackPhaseDatas[m_currPhaseIndex];

        // Setting up Damage
        float damage = CalculateDamage();

        // Setting Up Indicator
        StartIndicator(attackPosition, leapAttack.attackDuration);

        // Start The Leap 
        Vector3 startPos = m_transform.position;
        Vector3 landPos = attackPosition + leapAttack.landOffset;
        while (m_leapTimer < leapAttack.attackDuration)
        {
            if(!GameManager.IsGamePaused)
            {
                m_leapTimer += Time.deltaTime;
                float progress = m_leapTimer / leapAttack.attackDuration;

                transform.position = Vector3.Lerp(startPos, landPos, progress);
                Vector2 newHeightVector = new Vector2(0, Mathf.Sin(progress * Mathf.PI) * leapAttack.height);
                m_enemyTransform.localPosition = newHeightVector;
            }

            yield return null;
        }

        // Leap Attack Is Finished
        gameObject.layer = m_originalLayer;
        m_isAttacking = false;
        StartCooldown();
    }

    public override void ChangePhase(int phaseIndex)
    {
        if (m_currPhaseIndex == phaseIndex)
            return;     // Do Nothing

        if (phaseIndex >= m_attackPhaseDatas.Count)
            return;     // Nothing need to change

        m_currPhaseIndex = phaseIndex;
        m_cooldown = m_attackPhaseDatas[phaseIndex].cooldown;
    }

    private int CalculateDamage()
    {
        int damage = 1;

        if (m_stats)
            damage = (int)m_stats[StatType.Attack] * GameManager.GameDifficulty;

        return damage;
    }

    private void StartIndicator(Vector3 position, float duration)
    {
        GameObject damageIndicator = Instantiate(m_damageIndicatorPrefab, position, Quaternion.identity);
        if (damageIndicator.TryGetComponent(out DamageIndicator damageIndicatorComp))
            damageIndicatorComp.StartIndicator(m_indicatorScale, duration, CalculateDamage());
    }
}
