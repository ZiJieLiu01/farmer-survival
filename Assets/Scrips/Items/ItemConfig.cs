using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Item/ItemConfig")]
public class ItemConfig : ScriptableObject
{
    public string itemName;         // Item Name
    public Sprite itemIcon;         // Use to display in game, can be null

    public GameObject itemPrefab;   // In-game prefab
    public GameObject pickupPrefab; // pickup version
    public Sprite itemUI;
}