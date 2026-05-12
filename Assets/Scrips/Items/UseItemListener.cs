using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UseItemListener : MonoBehaviour
{
    [Header("Assign in Inspector")]
    [SerializeField] private Item m_item;

    private void OnEnable()
    {
        // Subscribe to weapon events
        EventManager.Subscribe(GameEventKeys.OnItemUse, OnUseItem);
    }

    private void OnDisable()
    {
        // Unsubscribe from weapon events
        EventManager.Unsubscribe(GameEventKeys.OnItemUse, OnUseItem);
    }

    // This method is called when the weapon attack event is fired
    private void OnUseItem()
    {
        if(m_item)
        {
            m_item.Use();
        }
    }
}
