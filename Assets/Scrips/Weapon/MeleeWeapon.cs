using UnityEngine;

public class MeleeWeapon : Weapon
{
    [SerializeField] private Collider2D m_collider2D;

    private Vector3 m_defaultPosition;

    private float m_attackTimer = 0f;           
    private bool m_isAttacking = false;
    private MeleeWeaponConfig m_meleeWeaponConfig;

    private Vector3 m_attackEndPos;
    private Vector3 m_attackStartPos;

    protected override void Awake()
    {
        base.Awake();
        m_itemOwner = m_transform.parent.gameObject;

        m_meleeWeaponConfig = m_itemConfig as MeleeWeaponConfig;
        if (m_meleeWeaponConfig == null)
            Debug.LogError($"{gameObject.name}'s has the wrong type of config!");

        m_defaultPosition = m_transform.localPosition;

        EventManager.Subscribe(GameEventKeys.OnPause, OnPause);
        EventManager.Subscribe(GameEventKeys.OnResume, OnResume);
    }

    private void OnDestroy()
    {
        EventManager.Unsubscribe(GameEventKeys.OnPause, OnPause);
        EventManager.Unsubscribe(GameEventKeys.OnResume, OnResume);
    }

    // Update is called once per frame
    protected override void Update()
    {
        base.Update();

        if (m_isAttacking && !GameManager.IsGamePaused)
        {
            m_attackTimer += Time.deltaTime;

            // Move the weapon towards the target position
            m_transform.position = Vector3.Lerp(m_attackStartPos, 
                m_attackEndPos, m_attackTimer / m_meleeWeaponConfig.attackSpeed);

            // If attack duration has passed, reset
            if (m_attackTimer >= m_meleeWeaponConfig.attackSpeed)
            {
                m_isAttacking = false;
                ResetToStart();
            }
        }
    }

    private void OnEnable()
    {
        ResetToStart();
    }

    public override void AttackCursorPos()
    {
        if (!m_isAttacking)
        {
            m_isAttacking = true;
            m_attackTimer = 0f;

            // Determine the direction of the attack (based on mouse position)
            Vector3 direction = (m_mouseWorldPos - m_transform.position).normalized;

            // Set the attack's end position (attack range)
            m_attackEndPos = m_transform.position + direction * m_meleeWeaponConfig.attackRange;
            m_attackStartPos = m_transform.position;

            // Enable the collider during the attack
            m_collider2D.enabled = true;

            // Optionally rotate weapon based on direction
            float attackAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            m_transform.rotation = Quaternion.Euler(0f, 0f, attackAngle);
        }
    }

    public void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Enemy"))
        {
            if(collision.TryGetComponent(out IDamageable damageable))
            {
                float ownerAttack = m_itemOwner.GetComponent<Stats>().GetStat(StatType.Attack);
                damageable.Damage(m_meleeWeaponConfig.baseDamage + ownerAttack);
            }

            if(collision.TryGetComponent(out IKnockbackable knockable))
            {
                knockable.ApplyKnockback(m_transform.position, m_meleeWeaponConfig.knockbackForce);
            }
        }
    }

    private void ResetToStart()
    {
        m_transform.localPosition = m_defaultPosition;
        m_transform.localRotation = Quaternion.identity;
        m_collider2D.enabled = false;
        m_isAttacking = false;
    }

    protected override bool FlipBasedOnCursor()
    {
        if (!m_spriteRenderer)
            return false;

        if(m_isAttacking)
        {
            m_spriteRenderer.flipX = false;     
            return false;
        }

        // Flip sprite
        bool shouldFlip = m_mouseWorldPos.x < m_transform.position.x;
        m_spriteRenderer.flipX = shouldFlip;

        // Change Position if Flipped
        Vector3 newLocPos = m_transform.localPosition;
        newLocPos.x = shouldFlip ? Mathf.Abs(newLocPos.x) : -Mathf.Abs(newLocPos.x);
        m_transform.localPosition = newLocPos;

        return shouldFlip;
    }

    protected override void LookAtCursor()
    {
        GetCursorWorldPosition();
    }

    private void OnPause()
    {
        if (m_isAttacking)
            m_collider2D.enabled = false;
    }

    private void OnResume()
    {
        if (m_isAttacking)
            m_collider2D.enabled = true;
    }
}
