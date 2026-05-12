using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DamagePopup : MonoBehaviour
{
    [SerializeField] private float m_moveYSpeed = 5f;
    [SerializeField] private float m_disappearTimer = 1f;
    [SerializeField] private float m_disappearSpeed = 1f;

    private bool m_shouldDisappear = false;
    private TextMesh m_textMesh;

    private void Awake()
    {
        m_textMesh = GetComponent<TextMesh>();
    }

    public void Setup(float damageAmount, Color? color = null)
    {
        if (!m_textMesh)
            return;

        m_textMesh.text = damageAmount.ToString();
        m_textMesh.color = color ?? Color.white;

        // This is here for the one that is permanently going to be on the scene
        m_shouldDisappear = true;
    }

    public void Setup(string text, Color? color = null)
    {
        if (!m_textMesh)
            return;

        m_textMesh.text = text;
        m_textMesh.color = color ?? Color.white;

        // This is here for the one that is permanently going to be on the scene
        m_shouldDisappear = true;
    }

    // Update is called once per frame
    void Update()
    {
        if (!m_textMesh || !m_shouldDisappear)
            return;

        transform.position += new Vector3(0, m_moveYSpeed) * Time.deltaTime;

        m_disappearTimer -= Time.deltaTime;
        if(m_disappearTimer < 0)
        {
            Color newColor = m_textMesh.color;
            newColor.a -= m_disappearSpeed * Time.deltaTime;

            if (newColor.a > 0f)
                m_textMesh.color = newColor;
            else
                Destroy(gameObject);
        }
    }
}
