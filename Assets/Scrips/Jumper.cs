using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(TargetableState))]
public class Jumper : MonoBehaviour
{
    [SerializeField, AutoBind] private TargetableState m_targetableState; 
    [SerializeField] private Transform m_shadow;

    private Vector2 m_shadowOffset;

    private void Awake()
    {
        if(m_shadow)
            m_shadowOffset = m_shadow.position;
    }

    public void Jump(Vector2 start, Vector2 end, float height, float duration,
        Action onLand = null)
    {
        StartCoroutine(JumpRoutine(start, end, height, duration, onLand));
    }

    private IEnumerator JumpRoutine(Vector2 start, Vector2 end, float height, float duration, 
        Action onLand)
    {
        // Becomes untargetable
        m_targetableState.SetUntargetable(true);

        // Start the jump
        float time = 0f;
        while (time < duration)
        {
            if (GameManager.IsGamePaused)
            {
                yield return null;  // Game is paused
                continue;
            }

            float t = time / duration;
            Vector2 pos = Vector2.Lerp(start, end, t);
            float verticalOffset = Mathf.Sin(t * Mathf.PI) * height;

            transform.position = pos + Vector2.up * verticalOffset;
            if (m_shadow != null) 
                m_shadow.position = pos + m_shadowOffset;

            time += Time.deltaTime;
            yield return null;
        }

        // Making sure it finishes at the end position
        transform.position = end;
        if (m_shadow != null) 
            m_shadow.position = end + m_shadowOffset;

        // Can be targeted again
        m_targetableState.SetUntargetable(false);

        onLand?.Invoke();
    }
}
