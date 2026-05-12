using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Chest : MonoBehaviour
{
    [SerializeField] private Sprite m_openChestSprite;
    [SerializeField] private SpriteRenderer m_spriteRenderer;
    private DropTableComponent m_dropTableComp;

    [Header("Item Drop")]
    [SerializeField] private bool m_isChestOpen = false;
    [SerializeField] private int m_itemDropCount = 3;
    [SerializeField] private float m_itemJumpHeight = 1f;
    [SerializeField] private float m_itemJumpTime = 1f;
    [SerializeField] private float m_scatterRadius = 4f;

    private void Awake()
    {
        m_dropTableComp = GetComponent<DropTableComponent>();
        if(m_dropTableComp == null )
        {
            Debug.LogError($"{gameObject.name} does not have a Drop Table Component!");
        }
    }

    public void OpenChest()
    {
        m_isChestOpen = true;
        m_spriteRenderer.sprite = m_openChestSprite;
        SpawnItems();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(!m_isChestOpen && collision.tag == "Player")
        {
            OpenChest();
        }
    }

    private void SpawnItems()
    {
        for(int i = 0; i < m_itemDropCount; i++)
        {
            GameObject itemObject = m_dropTableComp.DropItem();
            if (itemObject == null)
                continue;

            if(itemObject.TryGetComponent(out ItemDropMotion itemDropMotion))
            {
                itemDropMotion.JumpTo((Vector2)transform.position + 
                    Random.insideUnitCircle * m_scatterRadius, m_itemJumpHeight, m_itemJumpTime);
            }
        }
    }
}
