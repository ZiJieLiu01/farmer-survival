using System.Collections;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour, IMoveable, IKillable, IKnockbackable
{
    [Header("Auto Bind")]
    [SerializeField, AutoBind] private Rigidbody2D m_rigidbody2D;
    [SerializeField, AutoBind] private MovementController m_movement;
    [SerializeField, AutoBind] private HealthController m_healthComp;
    [SerializeField, AutoBind] private Stats m_stats;
    [SerializeField, AutoBind] private Animator m_animator;
    [SerializeField, AutoBind] private SpriteRenderer m_spriteRenderer;
    [SerializeField, AutoBind] private Collider2D m_collider2D;

    [Header("Knockback")]
    [SerializeField] private float m_knockbackDuration = .1f;

    [Header("Animator")]
    [SerializeField] private string m_runningStr = "Running";
    [SerializeField] private string m_deadStr = "Dead";

    private bool m_isBeingKnockback = false;
    private bool m_isAlive = true;
    private Vector2 m_moveInput;
    private Color m_iFrameColor;

    private void Awake()
    {
        m_iFrameColor = m_spriteRenderer.color;
        m_iFrameColor.a = .5f;

        EventManager.Subscribe(GameEventKeys.OnPause, OnPause);
        EventManager.Subscribe(GameEventKeys.OnResume, OnResume);
    }

    private void OnDestroy()
    {
        EventManager.Unsubscribe(GameEventKeys.OnPause, OnPause);
        EventManager.Unsubscribe(GameEventKeys.OnResume, OnResume);
    }

    void Update()
    {
        CheckInput();

        if (!m_isAlive || GameManager.IsGamePaused)
        {
            m_rigidbody2D.velocity = Vector2.zero;
            return;
        }

        FlipBasedOnCursor();
        CheckAndHandleDeath();
    }

    void FixedUpdate()
    {
        ((IMoveable)this).Move();
    }

    void IMoveable.Move()
    {
        if (m_isBeingKnockback)
            return;     // Don't do anything when being knockbacked

        if(m_moveInput == Vector2.zero)
        {
            m_animator.SetBool(m_runningStr, false);
            m_rigidbody2D.velocity = Vector2.zero;
            return;     // Not moving
        }

        // Move 
        m_animator.SetBool(m_runningStr, true);
        m_rigidbody2D.velocity = m_moveInput.normalized * m_movement.GetSpeed();
    }

    public void Death()
    {
        m_isAlive = false;
        this.enabled = false;
        EventManager.TriggerEvent(GameEventKeys.OnPlayerDeath);
    }

    private void CheckAndHandleDeath()
    {
        if (m_healthComp.CurrHealth <= 0f)
        {
            m_animator.SetBool(m_deadStr, true);
            Death();
        }
    }

    private void FlipBasedOnCursor()
    {
        // Get the position of the cursor in world space
        Vector3 mousePos = Input.mousePosition;
        mousePos.z = 10f;                           // Adjust Z to match the camera's view
        Vector3 worldMousePos = Camera.main.ScreenToWorldPoint(mousePos);

        // Determine whether the cursor is to the left or right of the player
        if (worldMousePos.x < transform.position.x)
            m_spriteRenderer.flipX = true;          // Cursor is to the left of the player
        else            
            m_spriteRenderer.flipX = false;         // Cursor is to the right of the player
    }

    // Called by Input System's "Move" action
    public void OnMove(InputAction.CallbackContext context)
    {
        m_moveInput = context.ReadValue<Vector2>();
    }

    // Called by Input System's "UseItem" action
    public void OnUseItem(InputAction.CallbackContext context)
    {
        //EventManager.TriggerEvent(GameEventKeys.OnItemUse);
    }

    private void CheckInput()
    {
        // Using Input instead of InputAction is because I can't 
        // seem to get hold left click to work

        if(!GameManager.IsInteractingWithUI && Input.GetKey(KeyCode.Mouse0) 
            && !GameManager.IsGamePaused)
        {
            EventManager.TriggerEvent(GameEventKeys.OnItemUse);
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (GameManager.IsGamePaused)
                EventManager.TriggerEvent(GameEventKeys.OnResume);
            else
                EventManager.TriggerEvent(GameEventKeys.OnPause);
        }
    }

    public void ApplyKnockback(Vector2 sourcePosition, float knockbackForce)
    {
        if (m_isBeingKnockback || !m_isAlive)
            return;

        Vector2 knockbackDirection = (Vector2)transform.position - sourcePosition;
        m_rigidbody2D.velocity = Vector2.zero; // Cancel existing velocity
        m_rigidbody2D.AddForce(knockbackDirection.normalized * knockbackForce, ForceMode2D.Impulse);

        StartCoroutine(KnockbackRoutine());
        IEnumerator KnockbackRoutine()
        {
            m_isBeingKnockback = true;

            yield return new WaitForSeconds(m_knockbackDuration);

            m_rigidbody2D.velocity = Vector2.zero;
            m_isBeingKnockback = false;        
        }
    }

    private void OnDrawGizmos()
    {
#if UNITY_EDITOR
        foreach (var node in PathfindingManager.GetAllNode())
        {
            Gizmos.color = node.isWalkable ? Color.green : Color.red;
            Vector3 nodePos = new(node.worldPosition.x, node.worldPosition.y, 0);
            Gizmos.DrawWireCube(nodePos, Vector3.one * 0.9f);

            // Draw moveCost as text
            GUIStyle style = new();
            style.normal.textColor = Color.white;
            style.fontSize = 12;
            Handles.Label(nodePos + Vector3.up * 0.2f, node.moveCost.ToString(), style);
        }
#endif
    }

    private void OnPause()
    {
        m_animator.enabled = false;
    }

    private void OnResume()
    {
        m_animator.enabled = true;
    }
}
