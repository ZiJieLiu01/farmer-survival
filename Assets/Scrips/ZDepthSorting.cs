using System.Collections.Generic;
using UnityEngine;

public class ZDepthSorting : MonoBehaviour
{
    [SerializeField] private List<SpriteRenderer> m_spriteRenderer = new();
    private Transform m_transform;
    private string m_uiTag = "UI";
    private int m_sortingLayerOffset = 10000;               // Avoid negatives

    private void Awake()
    {
        m_transform = transform;
    }

    private void OnDisable()
    {
        m_spriteRenderer.Clear();
    }

    private void LateUpdate()
    {
        RefreshRenderers();         // Refresh is needed because you can pickup / drop item
        UpdateOrderInLayer();
    }

    private void RefreshRenderers()
    {
        m_spriteRenderer.Clear();
        var all = GetComponentsInChildren<SpriteRenderer>();
        foreach (var r in all)
            if (!r.CompareTag(m_uiTag))
                m_spriteRenderer.Add(r);
    }

    private void UpdateOrderInLayer()
    {
        float yPos = m_transform.position.y;
        int currYPos = Mathf.FloorToInt(yPos);
        float yDecimal = yPos - currYPos;
        int newSortingOrder = m_sortingLayerOffset - currYPos;

        // Apply sorting order for rendering
        foreach (SpriteRenderer spriteRenderer in m_spriteRenderer)
        {
            spriteRenderer.sortingOrder = newSortingOrder;
        }

        // Apply fractional Y as negative Z offset to simulate depth
        Vector3 pos = m_transform.position;
        pos.z = yDecimal;
        m_transform.position = pos;
    }
}
