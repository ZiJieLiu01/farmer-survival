using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Enemy))]
public class AStarChase : MonoBehaviour
{
    [Header("Auto Bind")]
    [SerializeField, AutoBind] private Enemy m_enemy;
    [SerializeField, AutoBind] private Rigidbody2D m_rb2D;
    [SerializeField, AutoBind] private MovementController m_movement;
    [SerializeField, AutoBind] private SpriteRenderer m_spriteRenderer;

    [Header("Wall's Layer Mask")]
    [SerializeField] private LayerMask m_wallMask;

    [Header("Stop Distance")]
    [SerializeField] private float m_stopDistance = 0f;

    //////////////////////////////////////////////
    // Pathing
    //////////////////////////////////////////////
    private List<Vector3> m_currentPath;
    private int m_currentPathIndex;
    private float m_pathUpdateInverval = 5f;
    private float m_lastUpdatedTimer;
    private Vector2 m_lastTargetPosition;

    private Transform m_transform;                          // Use to keep track of current position

    private void Awake()
    {
        m_transform = transform;
    }

    private void Update()
    {
        if (!m_enemy.IsMoveable || !m_enemy.IsAlive)
            return;

        if (!m_enemy.TargetTransform || GameManager.IsGamePaused)
        {
            m_rb2D.velocity = Vector2.zero; // Stop from force apply to the object
            return;
        }

        Vector3 targetPos = m_enemy.TargetTransform.position;

        if (HasLineOfSightToTarget(targetPos))
        {
            if (IsCloseToTarget(targetPos))
                m_rb2D.velocity = Vector2.zero; // Stop moving
            else
                SimpleMoveTowardsTarget(targetPos);

            return; // Using simple pathing instead of a star
        }

        // Update path if the target has moved significantly or after a fixed interval
        m_lastUpdatedTimer += Time.deltaTime;
        if (m_lastUpdatedTimer > m_pathUpdateInverval ||
            Vector2.Distance(targetPos, m_lastTargetPosition) > 1f)
        {
            m_lastUpdatedTimer = 0f;
            m_lastTargetPosition = targetPos;
            CalculatePath(targetPos);
        }

        if (m_currentPath == null)
        {
            SimpleMoveTowardsTarget(targetPos);
        }
        else // Follow A*
        {
            FollowPath();
        }
    }

    private void CalculatePath(Vector3 targetPos)
    {
        Vector2Int start = PathfindingManager.WorldToGrid(m_transform.position);
        Vector2Int end = PathfindingManager.WorldToGrid(targetPos);
        m_currentPath = AStarPathfinder.FindPath(start, end);
        m_currentPathIndex = 0;

        if (m_currentPath != null)
        {
            m_currentPath[0] = m_transform.position;
        }
    }

    private void FollowPath()
    {
        if (m_currentPath != null && m_currentPathIndex < m_currentPath.Count)
        {
            Vector2 targetPos = m_currentPath[m_currentPathIndex];
            Vector2 dir = (targetPos - (Vector2)m_transform.position).normalized;

            m_rb2D.velocity = dir * m_movement.GetSpeed();
            m_spriteRenderer.flipX = dir.x < 0;

            // Advance to next node if close enough
            if (Vector2.Distance(m_transform.position, targetPos) < 0.5f)
            {
                m_currentPathIndex++;
            }
        }
        else
        {
            m_rb2D.velocity = Vector2.zero;
        }

    }

    /// <summary>
    /// Move toward target position in a stright line
    /// </summary>
    private void SimpleMoveTowardsTarget(Vector2 targetPos)
    {
        Vector2 dir = (targetPos - (Vector2)m_transform.position).normalized;
        m_rb2D.velocity = dir * m_movement.GetSpeed();
        m_spriteRenderer.flipX = dir.x < 0;
    }

    private bool HasLineOfSightToTarget(Vector2 targetPos)
    {
        Vector2 origin = m_transform.position;
        Vector2 dir = (targetPos - origin).normalized;
        float distance = Vector2.Distance(origin, targetPos);

        // Offset 
        float offsetAmount = 0.25f;

        Vector2[] rayOrigins = new Vector2[]
        {
            origin,                                         // center
            origin + Vector2.up * offsetAmount,             // top
            origin - Vector2.up * offsetAmount,             // bottom
            origin + Vector2.right * offsetAmount,          // right
            origin - Vector2.right * offsetAmount           // left
        };

        foreach (var rayOrigin in rayOrigins)
        {
            RaycastHit2D hit = Physics2D.Raycast(rayOrigin, dir, distance, m_wallMask);

            // If any ray hits something, there's no line of sight
            if (hit.collider != null)
                return false;
        }

        return true; // All rays clear
    }

    private bool IsCloseToTarget(Vector2 targetPos)
    {
        Vector2 origin = m_transform.position;
        Vector2 dir = (targetPos - origin).normalized;
        float distance = Vector2.Distance(origin, targetPos);

        if (distance <= m_stopDistance)
            return true;

        return false;
    }

    private void OnDrawGizmos()
    {
        if (m_currentPath == null || m_currentPath.Count < 2)
            return;

        Gizmos.color = Color.red;

        for (int i = 0; i < m_currentPath.Count - 1; i++)
        {
            Vector3 from = m_currentPath[i];
            Vector3 to = m_currentPath[i + 1];
            from.z = to.z = 0f;

            Gizmos.DrawLine(from, to);
        }
    }
}
