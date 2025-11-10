using UnityEngine;
using Cysharp.Threading.Tasks;
using System;

public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance { get; private set; }

    #region Save Configuration
    [Header("Save Configuration")]
    [SerializeField] private bool autoSave = true;
    [SerializeField] private float autoSaveInterval = 300f;

    private string currentSaveFile;
    private float autoSaveTimer = 0f;
    #endregion

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        InitializeSaveSystem();
    }

    private void Update()
    {
        if (autoSave)
        {
            autoSaveTimer += Time.deltaTime;

            if (autoSaveTimer >= autoSaveInterval)
            {
                AutoSaveGame().Forget();
                autoSaveTimer = 0f;
            }
        }
    }

    private void InitializeSaveSystem()
    {
        SaveSystem.EnsureSaveDirectoryExists();
        Debug.Log("Save system initialized");
    }

    #region Save/Load Game
    public async UniTask SaveGame(string saveName)
    {
        try
        {
            GameSaveData saveData = new GameSaveData();

            if (UniverseManager.Instance != null)
            {
                saveData.seedHash = UniverseManager.Instance.UniverseSeed;
            }

            if (PlayerPreferences.Instance != null)
            {
                PlayerData playerData = new PlayerData
                {
                    masterVolume = PlayerPreferences.Instance.Data.masterVolume,
                    sfxVolume = PlayerPreferences.Instance.Data.sfxVolume,
                    musicVolume = PlayerPreferences.Instance.Data.musicVolume,
                    hitmarkerVolume = PlayerPreferences.Instance.Data.hitmarkerVolume,
                    mouseSensitivity = PlayerPreferences.Instance.Data.mouseSensitivity,
                    invertY = PlayerPreferences.Instance.Data.invertY,
                    fullscreen = PlayerPreferences.Instance.Data.fullscreen,
                    resolutionWidth = PlayerPreferences.Instance.Data.resolutionWidth,
                    resolutionHeight = PlayerPreferences.Instance.Data.resolutionHeight,
                    qualityLevel = PlayerPreferences.Instance.Data.qualityLevel,
                    currentUniverseSeed = PlayerPreferences.Instance.Data.currentUniverseSeed,
                    totalPlanetsVisited = PlayerPreferences.Instance.Data.totalPlanetsVisited,
                    totalPlayTime = PlayerPreferences.Instance.Data.totalPlayTime,
                    shipSpeedLevel = PlayerPreferences.Instance.Data.shipSpeedLevel,
                    shipStorageLevel = PlayerPreferences.Instance.Data.shipStorageLevel,
                    shipScannerLevel = PlayerPreferences.Instance.Data.shipScannerLevel
                };
                saveData.playerData = playerData;
            }

            if (ShipStats.Instance != null)
            {
                saveData.shipSpeedLevel = ShipStats.Instance.SpeedLevel;
                saveData.shipStorageLevel = ShipStats.Instance.StorageLevel;
                saveData.shipScannerLevel = ShipStats.Instance.ScannerLevel;
            }

            if (InventorySystem.Instance != null)
            {
                saveData.inventoryData = InventorySystem.Instance.GetSaveData();
            }

            if (QuestManager.Instance != null)
            {
                saveData.questData = QuestManager.Instance.GetSaveData();
            }

            if (GameManager.Instance != null)
            {
                saveData.currentGameState = GameManager.Instance.CurrentState;

                if (GameManager.Instance.CurrentPlanet != null)
                {
                    saveData.currentPlanetSeed = GameManager.Instance.CurrentPlanet.planetSeed;
                }
            }

            string fileName = $"{saveName}.json";
            SaveSystem.SaveToFile(saveData, fileName);
            currentSaveFile = fileName;

            Debug.Log($"Game saved: {saveName}");
            await UniTask.Yield();
        }
        catch (Exception e)
        {
            Debug.LogError($"Error saving game: {e.Message}");
        }
    }

    public async UniTask<bool> LoadGame(string saveName)
    {
        try
        {
            string fileName = $"{saveName}.json";

            if (!SaveSystem.FileExists(fileName))
            {
                Debug.LogWarning($"Save file not found: {fileName}");
                return false;
            }

            GameSaveData saveData = SaveSystem.LoadFromFile<GameSaveData>(fileName);

            if (UniverseManager.Instance != null && !string.IsNullOrEmpty(saveData.seedHash))
            {
                UniverseManager.Instance.InitializeUniverse(saveData.seedHash);
            }

            if (PlayerPreferences.Instance != null && saveData.playerData != null)
            {
                PlayerPreferences.Instance.LoadData(saveData.playerData);
            }

            if (ShipStats.Instance != null)
            {
                ShipStats.Instance.SpeedLevel = saveData.shipSpeedLevel;
                ShipStats.Instance.StorageLevel = saveData.shipStorageLevel;
                ShipStats.Instance.ScannerLevel = saveData.shipScannerLevel;
            }

            if (InventorySystem.Instance != null && saveData.inventoryData != null)
            {
                InventorySystem.Instance.LoadInventory(saveData.inventoryData);
            }

            if (QuestManager.Instance != null && saveData.questData != null)
            {
                QuestManager.Instance.LoadQuests(saveData.questData);
            }

            currentSaveFile = fileName;

            Debug.Log($"Game loaded: {saveName}");
            await UniTask.Yield();
            return true;
        }
        catch (Exception e)
        {
            Debug.LogError($"Error loading game: {e.Message}");
            return false;
        }
    }

    private async UniTaskVoid AutoSaveGame()
    {
        Debug.Log("Auto-saving game...");
        await SaveGame("autosave");
    }
    #endregion

    #region Save Management
    public bool SaveExists(string saveName)
    {
        string fileName = $"{saveName}.json";
        return SaveSystem.FileExists(fileName);
    }

    public void DeleteSave(string saveName)
    {
        string fileName = $"{saveName}.json";
        SaveSystem.DeleteFile(fileName);
        Debug.Log($"Save deleted: {saveName}");
    }

    public string GetCurrentSaveFile()
    {
        return currentSaveFile;
    }

    public void SetAutoSave(bool enabled)
    {
        autoSave = enabled;
        Debug.Log($"Auto-save {(enabled ? "enabled" : "disabled")}");
    }
    #endregion

    #region Quick Save/Load
    public async UniTask QuickSave()
    {
        await SaveGame("quicksave");
        Debug.Log("Quick save completed");
    }

    public async UniTask<bool> QuickLoad()
    {
        bool success = await LoadGame("quicksave");

        if (success)
        {
            Debug.Log("Quick load completed");
        }
        else
        {
            Debug.LogWarning("No quick save found");
        }

        return success;
    }
    #endregion
}

#region Save Data Structures
[Serializable]
public class GameSaveData
{
    public string seedHash;
    public PlayerData playerData;
    public int shipSpeedLevel = 1;
    public int shipStorageLevel = 1;
    public int shipScannerLevel = 1;
    public InventoryData inventoryData;
    public System.Collections.Generic.List<QuestData> questData;
    public GameManager.GameState currentGameState;
    public int currentPlanetSeed;
    public string saveDate = DateTime.Now.ToString();
}

[Serializable]
public class InventoryData
{
    public System.Collections.Generic.List<ItemData> items = new System.Collections.Generic.List<ItemData>();
}

[Serializable]
public class ItemData
{
    public string itemId;
    public int quantity;
}

[Serializable]
public class QuestData
{
    public string questId;
    public int progress;
    public bool isCompleted;
}
#endregion