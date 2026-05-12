using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Shop/ShopItem")]
public class ShopItem : ScriptableObject
{
    public ItemConfig itemConfig;   // Item
    public int cost;                // Cost of the item
}
