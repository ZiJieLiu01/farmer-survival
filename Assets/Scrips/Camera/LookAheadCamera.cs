using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LookAheadCamera : MonoBehaviour
{
    [SerializeField] private Transform m_targetTransform;
    [SerializeField] private float m_lookAheadFactor = 2f;
    [SerializeField] private float m_lookAheadLimit = 3f;
    [SerializeField] private float m_movementSpeed = 3f;

    private Camera m_camera;
    private Vector3 m_lookAheadOffset;
    private Vector3 m_originalPosition;

    private void Awake()
    {
        m_camera = Camera.main;
        m_originalPosition = transform.position;
    }

    private void LateUpdate()
    {
        if (!m_targetTransform || GameManager.IsGamePaused)
            return;

        Vector3 cursorOffset = GetCursorOffset();
        m_lookAheadOffset = Vector3.Lerp(m_lookAheadOffset, cursorOffset, m_movementSpeed * Time.deltaTime);

        transform.position = new Vector3(
            m_targetTransform.position.x + m_lookAheadOffset.x,
            m_targetTransform.position.y + m_lookAheadOffset.y,
            m_originalPosition.z);
    }

    private Vector3 GetCursorOffset()
    {
        Vector3 mousePos = Input.mousePosition;
        Vector3 worldMousePos = m_camera.ScreenToWorldPoint(mousePos);
        worldMousePos.z = 0f;

        Vector3 directionToCursor = worldMousePos - m_targetTransform.position;
        Vector3 lookAheadOffset = directionToCursor * m_lookAheadFactor;

        if (lookAheadOffset.magnitude > m_lookAheadLimit)
            lookAheadOffset = lookAheadOffset.normalized * m_lookAheadLimit;

        return lookAheadOffset;
    }
}
