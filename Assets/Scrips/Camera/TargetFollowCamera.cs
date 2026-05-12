using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[ExecuteInEditMode]
public class TargetFollowCamera : MonoBehaviour
{
    [SerializeField] private Transform m_targetTransform;
    [SerializeField] private Vector3 m_offset = new Vector3(0f, 0f, -10f);

    private void LateUpdate()
    {
        if (m_targetTransform == null)
            return;

        transform.position = m_targetTransform.position + m_offset;
    }
}