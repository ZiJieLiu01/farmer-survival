using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] private StatusEffect m_effectToApply;

    [SerializeField] private float m_speed = 10.0f;
    [SerializeField] private float m_baseDamage = 1f;
    [SerializeField] private float m_flyDuration = 2f;

    private Vector2 m_velocity;
    private Transform m_transform;
    private Rigidbody2D m_rigidbody2D;
    private string m_ownerTag;

    // Setters
    public void SetBaseDamage(float baseDamage) { m_baseDamage = baseDamage; }
    public void SetProjectileSpeed(float speed) { m_speed = speed;}
    public void SetFlyDuration(float flyDuration) { m_flyDuration = flyDuration;}
    public void SetOwnerTag(string tag) {  m_ownerTag = tag;}

    private void Awake()
    {
        m_transform = transform;
    }

    private void Start()
    {
        m_velocity = m_transform.up * m_speed;

        if (!TryGetComponent(out m_rigidbody2D))
            Debug.LogError("Rigidbody2D missing from Projectile!");

        StartCoroutine(FlyDuration());
    }

    private void Update()
    {
        if(GameManager.IsGamePaused)
        {
            m_rigidbody2D.velocity = new Vector2();
        }
        else
        {
            m_rigidbody2D.velocity = m_velocity;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Wall"))
            Destroy(gameObject);

        if (collision.CompareTag(m_ownerTag))
            return;     // nothing will happen

        if (collision.TryGetComponent(out IDamageable damageable))
        {
            damageable.Damage(m_baseDamage);
            ApplyEffect(collision.gameObject);
            Destroy(gameObject);
        }
    }

    private IEnumerator FlyDuration()
    {
        float timer = 0f;

        while (timer < m_flyDuration)
        {
            if (!GameManager.IsGamePaused)
            {
                timer += Time.deltaTime;
            }

            yield return null; // wait 1 frame
        }

        Destroy(gameObject);
    }

    // Use for projectile that apply status effect
    private void ApplyEffect(GameObject gameObject)
    {
        if (m_effectToApply)
        {
            gameObject.GetComponent<UnitStatusEffects>()?.AddStatusEffect(m_effectToApply);
        }
    }
}
