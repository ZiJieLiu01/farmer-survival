using UnityEngine;

public class RangedWeapon : Weapon
{
    [Header("Projectile Spawn Point")]
    [SerializeField] private Transform m_projectileSpawnPoint;

    private Stats m_ownerStats;
    private RangeWeaponConfig m_rangeWeaponConfig;

    // FOR NOW!!!!
    private float m_timer = 0.0f;
    private bool m_canAttack = true;

    protected override void Awake()
    {
        base.Awake();

        m_rangeWeaponConfig = m_itemConfig as RangeWeaponConfig;
        if (m_rangeWeaponConfig == null)
            Debug.LogError($"{gameObject.name}'s has the wrong type of config!");
    }

    private void Start()
    {
        if(!m_itemOwner.TryGetComponent(out m_ownerStats))
            Debug.LogError($"{m_itemOwner.name} does not have stats component!");
    }

    // Update is called once per frame
    protected new void Update()
    {
        base.Update();

        if(!m_canAttack)
        {
            m_timer += Time.deltaTime;
            if (m_timer > m_rangeWeaponConfig.fireRate)
            {
                m_timer = 0.0f;
                m_canAttack = true;
            }
        }
    }

    public override void AttackCursorPos()
    {
        if (m_canAttack)
        {
            for (int i = 0; i < m_rangeWeaponConfig.projectileCount; i++)
            {
                // Setup the rotation
                Quaternion projectileRotation = m_transform.rotation * Quaternion.Euler(-m_rotationOffset);

                if (m_rangeWeaponConfig.spread)
                {
                    projectileRotation *= Quaternion.Euler(0f, 0f, 
                        Random.Range(-m_rangeWeaponConfig.spreadAmount, m_rangeWeaponConfig.spreadAmount));
                }

                // Spawn projectile
                GameObject newProjectile = Instantiate(m_rangeWeaponConfig.projectile, 
                    m_projectileSpawnPoint.position, projectileRotation);

                // Setup the projectile
                if(newProjectile.TryGetComponent(out Projectile projComp))
                {
                    projComp.SetOwnerTag(m_itemOwner.tag);
                    projComp.SetProjectileSpeed(m_rangeWeaponConfig.projectileSpeed);
                    if (m_ownerStats)
                        projComp.SetBaseDamage(m_ownerStats.GetStat(StatType.Attack) * m_rangeWeaponConfig.baseDamage);
                }  
            }

            m_canAttack = false;
        }
    }

    protected override void LookAtCursor()
    {
        // Get Cursor Location
        GetCursorWorldPosition();
        Vector3 direction = m_mouseWorldPos - m_transform.position;
        direction.z = 0;

        // Set the Weapon's rotation to face the cursor position
        m_transform.up = direction;
        m_transform.Rotate(m_rotationOffset);                   // Add the rotation offset
    }

    protected override bool FlipBasedOnCursor()
    {
        if (!m_spriteRenderer)
            return false;

        // Flip sprite
        bool shouldFlip = m_mouseWorldPos.x < m_transform.position.x;
        m_spriteRenderer.flipY = shouldFlip;

        // Change Position if Flipped
        Vector3 newLocPos = m_transform.localPosition;
        newLocPos.x = shouldFlip ? Mathf.Abs(newLocPos.x) : -Mathf.Abs(newLocPos.x);
        m_transform.localPosition = newLocPos;

        // Adjust spawn point position
        Vector3 spawnPos = m_projectileSpawnPoint.localPosition;
        spawnPos.y = shouldFlip ? -Mathf.Abs(spawnPos.y) : Mathf.Abs(spawnPos.y);
        m_projectileSpawnPoint.localPosition = spawnPos;

        return shouldFlip;
    }
}
