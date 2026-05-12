using System.Collections.Generic;
using UnityEngine;

public static class ItemDatabase
{
    private static Dictionary<StringId, ItemConfig> s_itemConfigs;

    static ItemDatabase()
    {
        LoadAllItems();
    }

    private static void LoadAllItems()
    {
        s_itemConfigs = new Dictionary<StringId, ItemConfig>();
        ItemConfig[] configs = Resources.LoadAll<ItemConfig>("ItemConfigs"); // Folder inside Resources

        foreach (var config in configs)
        {
            if (!string.IsNullOrEmpty(config.itemName))
            {
                s_itemConfigs[config.itemName] = config;
            }
            else
            {
                Debug.LogWarning($"ItemConfig '{config.name}' has no valid ID.");
            }
        }
    }

    public static ItemConfig GetConfigByID(StringId id)
    {
        if (s_itemConfigs == null)
            LoadAllItems();

        if (s_itemConfigs.TryGetValue(id, out var config))
            return config;

        Debug.LogWarning($"ItemConfig with ID '{id}' not found.");
        return null;
    }

    public static IReadOnlyDictionary<StringId, ItemConfig> GetAllItems() => s_itemConfigs;
}