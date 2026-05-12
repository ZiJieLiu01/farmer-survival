using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Shop/ShopInventory")]
public class ShopInventory : ScriptableObject
{
    [SerializeField] private List<ShopItem> m_availableItems;   // All the available items for sale

    // Read-Only
    public List<ShopItem> AvailableItems => m_availableItems;
}
