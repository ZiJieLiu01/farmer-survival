using System.IO;
using UnityEngine;

public static class SaveManager
{
    private static readonly string s_folderPath = "save\\";

    static SaveManager()
    {
        EventManager.Subscribe(GameEventKeys.OnPlayerDeath, DeleteAllSaves);
    }

    public static void SaveToFile(string path, object data)
    {
        string directoryPath = Path.Combine(Application.persistentDataPath, s_folderPath);
        if (!Directory.Exists(directoryPath))
        {
            Directory.CreateDirectory(directoryPath);
        }

        string fullPath = Path.Combine(directoryPath, path);
        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(fullPath, json);
    }

    public static T LoadFromFile<T>(string path) where T : class
    {
        string fullPath = Path.Combine(Application.persistentDataPath, s_folderPath, path);
        if(File.Exists(fullPath))
        {
            string json = File.ReadAllText(fullPath);
            return JsonUtility.FromJson<T>(json);
        }

        return null;
    }

    public static void DeleteAllSaves()
    {
        string directoryPath = Path.Combine(Application.persistentDataPath, s_folderPath);

        if (Directory.Exists(directoryPath))
        {
            string[] files = Directory.GetFiles(directoryPath);
            foreach (string file in files)
            {
                File.Delete(file);
            }
        }
    }

    public static bool HaveSave()
    {
        string directoryPath = Path.Combine(Application.persistentDataPath, s_folderPath);

        if (Directory.Exists(directoryPath))
        {
            string[] files = Directory.GetFiles(directoryPath);
            return files.Length > 0;
        }

        return false;
    }
}
