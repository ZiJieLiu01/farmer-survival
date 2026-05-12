using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DropTableComponent : MonoBehaviour 
{
    [SerializeField] private DropTable m_dropTable;

    public GameObject DropItem()
    {
        if (!m_dropTable)
        {
            Debug.LogWarning($"{gameObject.name} does not have a Drop Table!");
            return null;
        }

        GameObject itemPrefab = m_dropTable.GetItemToDrop();
        GameObject itemDropped = null;
        if(itemPrefab)
        {
            itemDropped = Instantiate(itemPrefab, gameObject.transform.position, Quaternion.identity);
        }

        return itemDropped;
    }
}
