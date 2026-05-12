using System.Collections;
using UnityEngine;

public class TargetableState : MonoBehaviour
{
    [Header("Auto Bind")]
    [SerializeField, AutoBind] private SpriteRenderer m_spriteRenderer;

    [Header("Change Color While Untargetable")]
    [SerializeField] private bool m_changeColor = false;

    private static readonly string s_kUntargetableLayer = "Undamageable";
    private Color m_untargetableColor;
    private Color m_originalColor;
    private int m_originalLayer;
    private bool m_isUntargetable = false;

    private void Awake()
    {
        // Setting up the layer
        m_originalLayer = gameObject.layer;

        // Setting up the color
        m_originalColor = m_spriteRenderer.color;
        m_untargetableColor = m_spriteRenderer.color;
        m_untargetableColor.a = .5f;
    }

    /// <summary>
    /// Manual Set Untargetable
    /// </summary>
    public void SetUntargetable(bool untargetable)
    {
        if (m_isUntargetable == untargetable)
            return; // No changes

        // Set to new layer
        m_isUntargetable = untargetable;
        if (untargetable)
            gameObject.layer = LayerMask.NameToLayer(s_kUntargetableLayer);
        else
            gameObject.layer = m_originalLayer;

        // Change color if needed
        if(m_changeColor)
        {
            m_spriteRenderer.color = untargetable ? m_untargetableColor : m_originalColor;
        }
    }

    /// <summary>
    /// Set object to be untargetable for a set amount of time
    /// </summary>
    public IEnumerator SetUntargetableRoutine(float duration)
    {
        float timer = 0f;

        SetUntargetable(true);
        
        while(timer < duration)
        {
            if (GameManager.IsGamePaused)
            {
                yield return null;  // Wait til next frame, don't stop coroutine
                continue;
            }

            timer += Time.deltaTime;
            yield return null;      // Wait til next frame
        }

        SetUntargetable(false);
    }
}
