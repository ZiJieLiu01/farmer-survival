using UnityEngine;

public class ItemPickup : Pickup
{
    [SerializeField] private ItemConfig m_itemConfig;

    private void Awake()
    {
        if (m_itemConfig.itemIcon != null)
            m_spriteRenderer.sprite = m_itemConfig.itemIcon;
        else
            m_spriteRenderer.sprite = GameManager.kDefaultItemSprite;
    }

    protected override void OnPickUp(GameObject gameObject)
    {
        if (gameObject.TryGetComponent(out Inventory inventoryComp))
        {
            GameObject itemObject = Instantiate(m_itemConfig.itemPrefab, gameObject.transform);
            Item item = itemObject.GetComponent<Item>();
            if (item != null)
            {
                inventoryComp.AddItem(item);
            }
        }
    }
}
