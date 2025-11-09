using UnityEngine;
using System.IO;

public static class SaveSystem
{
    private static string SaveDirectory
    {
        get
        {
            string appDataPath = System.Environment.GetFolderPath(System.Environment.SpecialFolder.ApplicationData);
            return Path.Combine(appDataPath, Application.companyName, Application.productName, "Saves");
        }
    }

    public static void EnsureSaveDirectoryExists()
    {
        if (!Directory.Exists(SaveDirectory))
        {
            Directory.CreateDirectory(SaveDirectory);
        }
    }

    public static string GetSavePath(string fileName)
    {
        EnsureSaveDirectoryExists();
        return Path.Combine(SaveDirectory, fileName);
    }

    public static void SaveToFile<T>(T data, string fileName)
    {
        try
        {
            string json = JsonUtility.ToJson(data, true);
            string path = GetSavePath(fileName);
            File.WriteAllText(path, json);
            Debug.Log($"Saved to: {path}");
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Failed to save {fileName}: {e.Message}");
        }
    }

    public static T LoadFromFile<T>(string fileName) where T : new()
    {
        try
        {
            string path = GetSavePath(fileName);

            if (!File.Exists(path))
            {
                Debug.LogWarning($"Save file not found: {path}");
                return new T();
            }

            string json = File.ReadAllText(path);
            T data = JsonUtility.FromJson<T>(json);
            Debug.Log($"Loaded from: {path}");
            return data;
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Failed to load {fileName}: {e.Message}");
            return new T();
        }
    }

    public static bool FileExists(string fileName)
    {
        string path = GetSavePath(fileName);
        return File.Exists(path);
    }

    public static void DeleteFile(string fileName)
    {
        try
        {
            string path = GetSavePath(fileName);
            if (File.Exists(path))
            {
                File.Delete(path);
                Debug.Log($"Deleted: {path}");
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Failed to delete {fileName}: {e.Message}");
        }
    }
}