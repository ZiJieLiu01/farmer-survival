using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Inventory : SaveableMonoBehaviour
{   
    [SerializeField] private List<Item> m_items;
    [SerializeField] private int m_currentSelectedIndex = 0;

    private readonly int kMaxInventorySlot = 5;
    private Transform m_transform;

    public override string SavePath => "inventory.json";

    protected override void OnObjectAwake()
    {
        base.OnObjectAwake();

        m_transform = transform;

        List<Item> tempItems = m_items;
        m_items = new List<Item>(new Item[kMaxInventorySlot]);
        for (int i = 0; i < tempItems.Count; i++)
        {
            if (i < kMaxInventorySlot)
                m_items[i] = tempItems[i];  // Add to the actual list
            else
                DropItem(tempItems[i]);     // Max Inventory Slot, so drop it
        }

        EnsureItemsAreInstantiated();
        UpdateItemActiveState();

    }

    private void OnEnable()
    {
        EventManager.Subscribe(GameEventKeys.OnPlayerDeath, DisableInventory);
    }

    protected override void OnObjectDisable()
    {
        EventManager.Unsubscribe(GameEventKeys.OnPlayerDeath, DisableInventory);
    }

    private void Update()
    {
        EnsureItemsAreInstantiated();
    }

    public void AddItem(Item item)
    {
        // If there is an empty slot, add to it
        int emptySlot = CheckForEmptySlot();
        if (emptySlot != -1)
        {
            m_items[emptySlot] = item;
            UpdateItemActiveState();
            return;
        }

        // Inventory is full, drop the current selected item and
        // replace the current selected item with the new one
        DropItem(m_items[m_currentSelectedIndex]);
        m_items[m_currentSelectedIndex] = item;
        UpdateItemActiveState();
    }

    public void DropItem(Item item)
    {
        if(m_items.Contains(item))
        {
            Instantiate(item.Config.pickupPrefab, 
                m_transform.position + new Vector3(2f,2f,0f), Quaternion.identity);
            Destroy(item.gameObject);
        }
    }

    public void DropItem(int index)
    {
        if (index >= 0 && index < kMaxInventorySlot &&
            m_items[index] != null)
        {
            Instantiate(m_items[index].Config.pickupPrefab, 
                m_transform.position + new Vector3(2f, 2f, 0f), Quaternion.identity);
            Destroy(m_items[index].gameObject);
        }
    }

    public void ChangeSelectedItem(int index)
    {
        m_currentSelectedIndex = index;
        UpdateItemActiveState();
    }

    private int CheckForEmptySlot()
    {
        for(int i = 0; i < kMaxInventorySlot; i++)
        {
            if (m_items[i] == null)
                return i;
        }

        return -1;
    }

    private void UpdateItemActiveState()
    {
        for(int i = 0; i < m_items.Count; i++)
        {
            if (m_items[i] != null)
            {
                m_items[i].gameObject.SetActive(i == m_currentSelectedIndex);
            }
        }
    }

    private void EnsureItemsAreInstantiated()
    {
        for (int i = 0; i < m_items.Count; i++)
        {
            if (m_items[i] != null && m_items[i].gameObject.scene.rootCount == 0)
            {
                // Instantiate the item and parent it to the inventory holder
                GameObject ItemObj = Instantiate(m_items[i].Config.itemPrefab, m_transform);
                m_items[i] = ItemObj.GetComponent<Item>();

                UpdateItemActiveState();
            }
        }
    }

    // Called by Input System's "InventorySelect" action
    public void OnInventorySelect(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            // Read which key was pressed (1-5 -> 0-4)
            int slotIndex = int.Parse(context.control.name) - 1;
            ChangeSelectedItem(slotIndex);
        }
    }

    public void SwapItem(int slotIndex, int otherSlotIndex)
    {
        if(slotIndex != otherSlotIndex &&
            slotIndex >= 0 && slotIndex < kMaxInventorySlot &&
            otherSlotIndex >= 0 && otherSlotIndex < kMaxInventorySlot)
        {
            Item tempItem = m_items[slotIndex];
            m_items[slotIndex] = m_items[otherSlotIndex];
            m_items[otherSlotIndex] = tempItem;

            UpdateItemActiveState();
        }
    }

    public Item GetItemFromIndex(int index)
    {
        if (index >= 0 && index < kMaxInventorySlot)
            return m_items[index];

        return null;
    }

    private void DisableInventory()
    {
        for (int i = 0; i < m_items.Count; i++)
        {
            if (m_items[i] != null)
            {
                m_items[i].gameObject.SetActive(false);
            }
        }
        enabled = false;
    }

    //////////////////////////////////////////////////////////////////
    // ISaveable
    //////////////////////////////////////////////////////////////////

    public override void OnSave()
    {
        InventoryData data = new();
        data.selectedIndex = m_currentSelectedIndex;

        foreach(var item in m_items)
        {
            if (item != null)
            {
                data.itemIDs.Add(item.Config.itemName);
            }
            else
                data.itemIDs.Add("");
        }

        SaveManager.SaveToFile(SavePath, data);
    }

    public override void OnLoad()
    {
        InventoryData data = SaveManager.LoadFromFile<InventoryData>(SavePath);
        if (data == null)
            return;

        ////////////////////////////////////////////////
        // There is a save
        ////////////////////////////////////////////////

        // Remove all the current items
        foreach (var item in m_items)
        {
            if (item != null && item.gameObject.scene.rootCount != 0)
                Destroy(item.gameObject);
        }

        // Load items
        for (int i = 0; i < kMaxInventorySlot; i++)
        {
            StringId id = data.itemIDs[i];
            if (!string.IsNullOrEmpty(id))
            {
                var config = ItemDatabase.GetConfigByID(id);
                if (config != null)
                {
                    m_items[i] = config.itemPrefab.GetComponent<Item>();
                }
            }  
        }

        // Load selected index
        m_currentSelectedIndex = data.selectedIndex;

        UpdateItemActiveState();
    }
}

[System.Serializable]
public class InventoryData
{
    public List<string> itemIDs = new();
    public int selectedIndex = 0;
}