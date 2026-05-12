using UnityEngine;

public class ExpOrb : MonoBehaviour
{
    [SerializeField] private float m_initialSpeed = 3f;       // Speed away from the player
    [SerializeField] private float m_returnSpeed = 6f;        // Speed heading towards the player
    [SerializeField] private float m_curveDuration = 0.5f;    // How long to fly away

    private int m_expAmount = 1;             // How much exp to give

    private Transform m_player;
    private Vector3 m_awayDirection;
    private float m_timer = 0f;
    private bool m_returning = false;

    public void SetExpAmount(int exp) {  m_expAmount = exp; }

    void Start()
    {
        m_player = GameObject.FindWithTag("Player")?.transform;

        if (m_player != null)
        {
            // Find a direction that’s roughly away from the player, with some randomness
            Vector2 toPlayer = (transform.position - m_player.position).normalized;
            Vector2 perpendicular = Vector2.Perpendicular(toPlayer).normalized;
            float angleOffset = Random.Range(-0.5f, 0.5f); // Curve variance

            m_awayDirection = (toPlayer + perpendicular * angleOffset).normalized;
        }
    }

    void Update()
    {
        if (m_player == null) return;

        m_timer += Time.deltaTime;

        if (!m_returning)
        {
            // Fly away first
            transform.position += m_awayDirection * m_initialSpeed * Time.deltaTime;

            if (m_timer >= m_curveDuration)
            {
                m_returning = true;
            }
        }
        else
        {
            // Then home in
            Vector3 toPlayer = (m_player.position - transform.position).normalized;
            transform.position += toPlayer * m_returnSpeed * Time.deltaTime;

            if (Vector3.Distance(transform.position, m_player.position) < 0.5f)
            {
                GiveExpToPlayer();
                Destroy(gameObject);
            }
        }
    }

    void GiveExpToPlayer()
    {
        if(m_player.TryGetComponent(out LevelProgression playerLevel))
        {
            playerLevel.AddExp(m_expAmount);
        }
    }
}
