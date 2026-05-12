using UnityEngine;
using UnityEngine.EventSystems;

public class InventorySlot : MonoBehaviour, IDropHandler
{
    private InventoryItem m_childInventoryItem;

    private void Awake()
    {
        m_childInventoryItem = GetComponentInChildren<InventoryItem>();
    }

    public void OnDrop(PointerEventData eventData)
    {
        InventoryItem newInventoryItem = eventData.pointerDrag.GetComponent<InventoryItem>();
        int otherIndex = newInventoryItem.GetSlotIndex();
        m_childInventoryItem.SwapWithIndex(otherIndex);
    }
}
