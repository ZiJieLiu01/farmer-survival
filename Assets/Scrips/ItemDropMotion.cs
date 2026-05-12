using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemDropMotion : MonoBehaviour
{
    [SerializeField] private Transform m_itemTransform;
    [SerializeField] private Collider2D m_collider;

    private Vector3 m_startPos;
    private Vector3 m_targetPos;
    private float m_jumpHeight;
    private float m_jumpDuration;
    private float m_elapsedTime = 0f;

    public void JumpTo(Vector3 target, float jumpHeight, float jumpTime)
    {
        m_startPos = transform.position;
        m_targetPos = target;
        m_jumpHeight = jumpHeight;
        m_jumpDuration = jumpTime;
    }

    private void Update()
    {
        if (m_elapsedTime >= m_jumpDuration)
        {
            m_collider.enabled = true;
            return;
        }

        m_collider.enabled = false;
        m_elapsedTime += Time.deltaTime;
        float step = Mathf.SmoothStep(0f, 1f, m_elapsedTime / m_jumpDuration);
        transform.position = Vector2.Lerp(m_startPos, m_targetPos, step);

        if (m_itemTransform)
        {
            Vector2 newHeightVector = new Vector2(0, Mathf.Sin(step * Mathf.PI) * m_jumpHeight);
            m_itemTransform.localPosition = newHeightVector;
        }
    }
}
