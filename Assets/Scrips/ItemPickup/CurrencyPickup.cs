using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CurrencyPickup : Pickup
{
    [SerializeField] int m_coinsToAdd = 1;

    protected override void RotateItemIcon()
    {
        m_itemTransform.Rotate(0f, .5f, 0f);
    }

    protected override void OnPickUp(GameObject gameObject)
    {
        // Assuming it is player because player tag

        CurrencyManager inventoryComp = gameObject.GetComponent<CurrencyManager>();
        if(inventoryComp)
        {
            inventoryComp.AddCoins(m_coinsToAdd);
        }
    }
}
