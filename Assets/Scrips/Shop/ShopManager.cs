using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShopManager : MonoBehaviour
{
    [Header("Assign in Inspector")]
    [SerializeField] private GameObject m_shopSlotPrefab;

    [Header("Shop Setting")]
    [SerializeField] private ShopInventory m_inventory;     // All the items for sale
    [SerializeField] private Transform[] m_slotTransforms;  // Transform for each shop's slot

    private ShopSlot[] m_slots;                             // To manage each slot

    private void Start()
    {
        GenerateShop();
    }

    private void GenerateShop()
    {
        int numberOfSlots = m_slotTransforms.Length;   
        m_slots = new ShopSlot[numberOfSlots];

        // Randomly select unique items
        List<ShopItem> selectedItems = new List<ShopItem>();
        while(selectedItems.Count < numberOfSlots)
        {
            ShopItem randomItem = m_inventory.AvailableItems[Random.Range(0, m_inventory.AvailableItems.Count)];
            if(!selectedItems.Contains(randomItem))
                selectedItems.Add(randomItem);
        }

        // Instantiate shop slots
        for(int i = 0; i < numberOfSlots; i++)
        {
            if (i > selectedItems.Count)
                break;      // There are no more unique items to generate

            GameObject slotObj = Instantiate(m_shopSlotPrefab, m_slotTransforms[i].transform);
            if(slotObj.TryGetComponent(out ShopSlot shopSlotComp))
            {
                shopSlotComp.Init(selectedItems[i]);
                m_slots[i] = shopSlotComp;
            }
        }
    }
}
