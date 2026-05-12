using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public struct ItemDropChance
{
    public GameObject gameObject;
    public float chanceToDrop;
}

[CreateAssetMenu(menuName = "DropTable")]
public class DropTable : ScriptableObject
{
    [SerializeField] private List<ItemDropChance> m_dropTable;

    public GameObject GetItemToDrop()
    {
        float rand = Random.Range(0f, 100f);
        foreach (ItemDropChance item in m_dropTable)
        {
            rand -= item.chanceToDrop;
            if (rand <= 0f)
            {
                return item.gameObject;
            }
        }

        return null;
    }
}
