using System.Collections;
using UnityEngine;

public abstract class Enemy : MonoBehaviour, IKillable, IKnockbackable
{
    [SerializeField, AutoBind] protected Rigidbody2D m_rb2D;

    [Header("Target")]
    [SerializeField] protected Transform m_targetTransform;

    [Header("Contact Damage")]
    [SerializeField] private bool m_haveContactDamage = true;
    [SerializeField] private float m_knockbackForce = 20f;

    [Header("Death")]
    [SerializeField] protected float m_timeBeforeDestory = 2f;
    [SerializeField] GameObject m_expOrbPrefab;
    [SerializeField] private int m_expToGive = 1;

    [Header("IFrame")]
    [SerializeField] private string m_iframeLayer = "Undamageable";

    protected Stats m_stats;
    protected HealthController m_healthComponent;
    protected Animator m_animator;
    protected Transform m_transform;
    protected SpriteRenderer m_spriteRenderer;
    protected bool m_isAlive = true;
    protected Collider2D[] m_colliders;
    protected bool m_isBeingKnockback = false;
    protected bool m_giveExpOnDeath = true;

    // Read-only
    public Transform TargetTransform => m_targetTransform;
    public bool IsMoveable => !m_isBeingKnockback;
    public bool IsAlive => m_isAlive;

    public void SetTarget(Transform targetTransform) 
    { 
        m_targetTransform = targetTransform;
    }

    public void SetGiveExpOnDeath(bool giveExpOnDeath) { m_giveExpOnDeath= giveExpOnDeath; }

    protected virtual void Awake()
    {
        if (!TryGetComponent(out m_healthComponent))
            Debug.LogError($"{gameObject.name} is missing a HealthComponent");

        if (!TryGetComponent(out m_animator))
        {
            m_animator = GetComponentInChildren<Animator>();
        }

        if (!TryGetComponent(out m_stats))
            Debug.LogError($"{gameObject.name} is missing a Stats Component");

        if (!TryGetComponent(out m_spriteRenderer))
        {
            m_spriteRenderer = GetComponentInChildren<SpriteRenderer>();
            if(!m_spriteRenderer)
                Debug.LogError($"{gameObject.name} is missing a Sprite Renderer");
        }

        m_colliders = GetComponents<Collider2D>();

        m_transform = transform;
    }

    protected virtual void Start()
    {
        EventManager.Subscribe(GameEventKeys.OnPlayerDeath, OnPause);
        EventManager.Subscribe(GameEventKeys.OnPause, OnPause);
        EventManager.Subscribe(GameEventKeys.OnResume, OnResume);
    }

    protected virtual void OnDisable()
    {
        EventManager.Unsubscribe(GameEventKeys.OnPlayerDeath, OnPause);
        EventManager.Unsubscribe(GameEventKeys.OnPause, OnPause);
        EventManager.Unsubscribe(GameEventKeys.OnResume, OnResume);
    }

    // Update is called once per frame
    protected virtual void Update()
    {
        if (m_healthComponent.CurrHealth <= 0f)
        {
            ((IKillable)this).Death();
            return;
        }
    }

    private void _OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Player") && m_haveContactDamage)
        {
            float baseDamage = m_stats.GetStat(StatType.Attack);

            collision.gameObject.GetComponent<IDamageable>()?
                .Damage(baseDamage);
            collision.gameObject.GetComponent<IKnockbackable>()?
                .ApplyKnockback(m_transform.position, m_knockbackForce);
        }
    }

    void IKillable.Death()
    {
        m_isAlive = false;
        if(m_animator)
            m_animator.SetBool("Dead", true);

        for (int i = 0; i < m_colliders.Length; i++)
            m_colliders[i].enabled = false;

        if (TryGetComponent(out EnemyAttackManager attackManager))
            attackManager.enabled = false;

        m_rb2D.velocity = Vector2.zero;
        enabled = false;
        StartCoroutine(DeadTimer());
    }

    private IEnumerator DeadTimer()
    {
        yield return new WaitForSeconds(m_timeBeforeDestory);
        DestroyAndDropLoot();
    }

    private void DestroyAndDropLoot()
    {
        GetComponent<DropTableComponent>()?.DropItem();
        GameObject newExpOrbObject = Instantiate(m_expOrbPrefab, m_transform.position, Quaternion.identity);
        if(newExpOrbObject.TryGetComponent(out ExpOrb expOrbComp))
        {
            expOrbComp.SetExpAmount(m_expToGive);
        }

        Destroy(gameObject);
    }

    public void ApplyKnockback(Vector2 sourcePosition, float knockbackForce)
    {
        if (m_isBeingKnockback)
            return;

        Vector2 knockbackDirection = (Vector2)transform.position - sourcePosition;
        m_rb2D.velocity = Vector2.zero; // Cancel existing velocity
        m_rb2D.AddForce(knockbackDirection.normalized * knockbackForce, ForceMode2D.Impulse);

        StartCoroutine(KnockbackRoutine());
        IEnumerator KnockbackRoutine()
        {
            m_isBeingKnockback = true;
            int previousLayer = gameObject.layer;
            gameObject.layer = LayerMask.NameToLayer(m_iframeLayer);

            yield return new WaitForSeconds(.2f);

            gameObject.layer = previousLayer;
            m_rb2D.velocity = Vector2.zero;
            m_isBeingKnockback = false;
        }
    }

    private void OnPause()
    {
        if(m_animator)
            m_animator.enabled = false;
    }

    private void OnResume()
    {
        if (m_animator)
            m_animator.enabled = true;
    }
}
