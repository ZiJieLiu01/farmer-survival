using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;
using Unity.VisualScripting;

public class ShopSlot : MonoBehaviour
{
    [Header("Assign in Inspector")]
    [SerializeField] private Image m_itemImage;
    [SerializeField] private Text m_priceText;
    [SerializeField] private Text m_itemNameText;

    [Header("Slot Setting")]
    [SerializeField] private string m_interactorTag = "Player";     // Tag for who can interact with the slot 

    private ShopItem m_shopItem;                                    // Shop Item for this slot

    public void Init(ShopItem shopItem)
    {
        m_shopItem = shopItem;
        m_priceText.text = shopItem.cost.ToString();
        m_itemNameText.text = shopItem.itemConfig.itemName;

        if(shopItem.itemConfig.itemIcon)    // If the item has its own display, use it
            m_itemImage.sprite = shopItem.itemConfig.itemIcon;
        else                                // else, use the default display
            m_itemImage.sprite = GameManager.kDefaultItemSprite;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Check for tag and get the inventory component
        if (collision.CompareTag(m_interactorTag) && 
            collision.TryGetComponent(out CurrencyManager inventoryComp))
        {
            if(inventoryComp.CanAfford(m_shopItem.cost))
            {
                // Interactor have enough coins
                inventoryComp.SpendCoins(m_shopItem.cost);
                GiveItemToInteractor(collision.gameObject);
            }
        }
    }

    private void GiveItemToInteractor(GameObject interactor)
    {
        if(interactor.TryGetComponent(out Inventory inventory))
        {
            GameObject newWeapon = Instantiate(m_shopItem.itemConfig.itemPrefab, interactor.transform);
            Item item = newWeapon.GetComponent<Item>();

            if (item != null)
                inventory.AddItem(item);
        }

        Destroy(gameObject);    // Remove shop slot
    }
}
