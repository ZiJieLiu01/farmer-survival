using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class InventoryItem : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IDropHandler
{
    [SerializeField, AutoBind] private Inventory m_inventory;
    [SerializeField, AutoBind] private Canvas m_canvas;
    [SerializeField] private int m_slotIndex;
    [SerializeField] private Image m_image;
    [SerializeField] private Image m_selectedImage;

    private string m_inventoryPanelTag = "InventoryPanel";

    private Transform m_transform;
    private Transform m_parent;

    private void Awake()
    {
        m_transform = transform;
    }

    private void Update()
    {
        m_image.enabled = true;
        Item item = m_inventory.GetItemFromIndex(m_slotIndex);
        if (item != null)
        {
            ItemConfig itemConfig = item.Config;
            if (itemConfig.itemUI != null)
                m_image.sprite = itemConfig.itemUI;
            else
                m_image.sprite = GameManager.kDefaultItemSprite;
        }
        else
        {
            m_image.enabled = false;
        }
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        m_image.raycastTarget = false;
        m_parent = m_transform.parent;
        m_transform.SetParent(m_canvas.transform, true);
        GameManager.IsInteractingWithUI = true;
    }

    public void OnDrag(PointerEventData eventData)
    {
        m_transform.position = Input.mousePosition;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        m_image.raycastTarget = true;
        m_transform.SetParent(m_parent);

        if(eventData.pointerEnter == null ||
            !eventData.pointerEnter.CompareTag(m_inventoryPanelTag))
        {
            m_inventory.DropItem(m_slotIndex);
        }
        GameManager.IsInteractingWithUI = false;
    }

    public void SetParent(Transform parent) { m_parent = parent; }
    public int GetSlotIndex() { return m_slotIndex; }
    public void SwapWithIndex(int otherIndex)
    {
        m_inventory.SwapItem(m_slotIndex, otherIndex);
    }

    public void OnDrop(PointerEventData eventData)
    {
        InventoryItem newInventoryItem = eventData.pointerDrag.GetComponent<InventoryItem>();
        int otherIndex = newInventoryItem.GetSlotIndex();

        m_inventory.SwapItem(m_slotIndex, otherIndex);
    }
}
