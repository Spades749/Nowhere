using UnityEngine;
using System.IO;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;

public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance { get; private set; }

    [Header("Save Configuration")]
    [SerializeField] private bool autoSave = true;
    [SerializeField] private float autoSaveInterval = 300f; // 5 minutes

    private string saveDirectory;
    private string currentSaveFile;
    private float autoSaveTimer = 0f;

    #region Events
    public System.Action OnSaveStarted;
    public System.Action OnSaveCompleted;
    public System.Action OnLoadStarted;
    public System.Action OnLoadCompleted;
    #endregion

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            InitializeSaveSystem();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Update()
    {
        if (autoSave)
        {
            autoSaveTimer += Time.deltaTime;
            if (autoSaveTimer >= autoSaveInterval)
            {
                autoSaveTimer = 0f;
                AutoSaveGame().Forget();
            }
        }
    }

    private void InitializeSaveSystem()
    {
        string appDataPath = System.Environment.GetFolderPath(
            System.Environment.SpecialFolder.ApplicationData
        );

        saveDirectory = Path.Combine(
            appDataPath,
            Application.companyName,
            Application.productName,
            "Saves"
        );

        if (!Directory.Exists(saveDirectory))
        {
            Directory.CreateDirectory(saveDirectory);
        }

        Debug.Log($"Save system initialized. Directory: {saveDirectory}");
    }

    #region Save Game
    public async UniTask SaveGame(string saveName = "autosave")
    {
        OnSaveStarted?.Invoke();

        try
        {
            GameSaveData saveData = new GameSaveData
            {
                saveVersion = Application.version,
                saveDate = System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                universeSeed = UniverseManager.Instance.UniverseSeed,

                // Player data
                playerPosition = GetPlayerPosition(),
                shipStats = GetShipStats(),
                inventory = GetInventoryData(),

                // Planets data
                visitedPlanets = GetVisitedPlanetsData(),
                modifiedPlanets = GetModifiedPlanetsData(),

                // Progress
                totalPlayTime = PlayerPreferences.Instance.Data.totalPlayTime,
                planetsVisited = PlayerPreferences.Instance.Data.totalPlanetsVisited,

                // Quests
                activeQuests = GetActiveQuestsData(),
                completedQuests = GetCompletedQuestsData()
            };

            string json = JsonUtility.ToJson(saveData, true);
            string savePath = Path.Combine(saveDirectory, $"{saveName}.json");

            await File.WriteAllTextAsync(savePath, json);

            currentSaveFile = savePath;

            Debug.Log($"Game saved to: {savePath}");
            OnSaveCompleted?.Invoke();
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Failed to save game: {e.Message}");
        }
    }

    private async UniTaskVoid AutoSaveGame()
    {
        if (GameManager.Instance.CurrentState == GameManager.GameState.SpaceExploration ||
            GameManager.Instance.CurrentState == GameManager.GameState.PlanetExploration)
        {
            await SaveGame("autosave");
        }
    }
    #endregion

    #region Load Game
    public async UniTask<bool> LoadGame(string saveName = "autosave")
    {
        OnLoadStarted?.Invoke();

        try
        {
            string savePath = Path.Combine(saveDirectory, $"{saveName}.json");

            if (!File.Exists(savePath))
            {
                Debug.LogWarning($"Save file not found: {savePath}");
                return false;
            }

            string json = await File.ReadAllTextAsync(savePath);
            GameSaveData saveData = JsonUtility.FromJson<GameSaveData>(json);

            // Restore universe
            if (UniverseManager.Instance != null)
            {
                UniverseManager.Instance.SetUniverseSeed(saveData.universeSeed);
            }

            // Restore player
            RestorePlayerPosition(saveData.playerPosition);
            RestoreShipStats(saveData.shipStats);
            RestoreInventory(saveData.inventory);

            // Restore planets
            RestoreVisitedPlanets(saveData.visitedPlanets);
            RestoreModifiedPlanets(saveData.modifiedPlanets);

            // Restore progress
            PlayerPreferences.Instance.Data.totalPlayTime = saveData.totalPlayTime;
            PlayerPreferences.Instance.Data.totalPlanetsVisited = saveData.planetsVisited;

            // Restore quests
            RestoreQuests(saveData.activeQuests, saveData.completedQuests);

            currentSaveFile = savePath;

            Debug.Log($"Game loaded from: {savePath}");
            OnLoadCompleted?.Invoke();

            return true;
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Failed to load game: {e.Message}");
            return false;
        }
    }
    #endregion

    #region Save Data Gathering
    private Vector3 GetPlayerPosition()
    {
        // TODO: Implémenter selon votre système de joueur
        return Vector3.zero;
    }

    private ShipStatsData GetShipStats()
    {
        if (GameManager.Instance.PlayerShip != null)
        {
            return new ShipStatsData
            {
                speedLevel = GameManager.Instance.PlayerShip.speedLevel,
                storageLevel = GameManager.Instance.PlayerShip.storageLevel,
                scannerLevel = GameManager.Instance.PlayerShip.scannerLevel
            };
        }
        return new ShipStatsData();
    }

    private InventoryData GetInventoryData()
    {
        // TODO: Implémenter selon votre système d'inventaire
        return new InventoryData
        {
            items = new List<ItemData>()
        };
    }

    private List<string> GetVisitedPlanetsData()
    {
        // TODO: Récupérer la liste des planètes visitées
        return new List<string>();
    }

    private List<PlanetModificationData> GetModifiedPlanetsData()
    {
        // TODO: Récupérer les modifications de terrain de chaque planète
        return new List<PlanetModificationData>();
    }

    private List<QuestData> GetActiveQuestsData()
    {
        // TODO: Implémenter selon votre système de quêtes
        return new List<QuestData>();
    }

    private List<string> GetCompletedQuestsData()
    {
        // TODO: Implémenter selon votre système de quêtes
        return new List<string>();
    }
    #endregion

    #region Data Restoration
    private void RestorePlayerPosition(Vector3 position)
    {
        // TODO: Implémenter la restauration de la position
        Debug.Log($"Restoring player position: {position}");
    }

    private void RestoreShipStats(ShipStatsData stats)
    {
        if (GameManager.Instance.PlayerShip != null)
        {
            GameManager.Instance.PlayerShip.speedLevel = stats.speedLevel;
            GameManager.Instance.PlayerShip.storageLevel = stats.storageLevel;
            GameManager.Instance.PlayerShip.scannerLevel = stats.scannerLevel;
        }
    }

    private void RestoreInventory(InventoryData inventory)
    {
        // TODO: Implémenter la restauration de l'inventaire
        Debug.Log($"Restoring inventory with {inventory.items.Count} items");
    }

    private void RestoreVisitedPlanets(List<string> visitedPlanets)
    {
        // TODO: Marquer les planètes comme visitées
        Debug.Log($"Restoring {visitedPlanets.Count} visited planets");
    }

    private void RestoreModifiedPlanets(List<PlanetModificationData> modifications)
    {
        // TODO: Appliquer les modifications de terrain
        Debug.Log($"Restoring {modifications.Count} planet modifications");
    }

    private void RestoreQuests(List<QuestData> activeQuests, List<string> completedQuests)
    {
        // TODO: Restaurer les quêtes
        Debug.Log($"Restoring {activeQuests.Count} active quests and {completedQuests.Count} completed");
    }
    #endregion

    #region Utility
    public bool SaveExists(string saveName)
    {
        string savePath = Path.Combine(saveDirectory, $"{saveName}.json");
        return File.Exists(savePath);
    }

    public void DeleteSave(string saveName)
    {
        string savePath = Path.Combine(saveDirectory, $"{saveName}.json");
        if (File.Exists(savePath))
        {
            File.Delete(savePath);
            Debug.Log($"Deleted save: {savePath}");
        }
    }

    public List<string> GetAllSaves()
    {
        List<string> saves = new List<string>();

        if (Directory.Exists(saveDirectory))
        {
            string[] files = Directory.GetFiles(saveDirectory, "*.json");
            foreach (string file in files)
            {
                saves.Add(Path.GetFileNameWithoutExtension(file));
            }
        }

        return saves;
    }
    #endregion
}

#region Save Data Structures
[System.Serializable]
public class GameSaveData
{
    public string saveVersion;
    public string saveDate;
    public string universeSeed;

    // Player
    public Vector3 playerPosition;
    public ShipStatsData shipStats;
    public InventoryData inventory;

    // Planets
    public List<string> visitedPlanets;
    public List<PlanetModificationData> modifiedPlanets;

    // Progress
    public float totalPlayTime;
    public int planetsVisited;

    // Quests
    public List<QuestData> activeQuests;
    public List<string> completedQuests;
}

[System.Serializable]
public class ShipStatsData
{
    public int speedLevel = 1;
    public int storageLevel = 1;
    public int scannerLevel = 1;
}

[System.Serializable]
public class InventoryData
{
    public List<ItemData> items;
}

[System.Serializable]
public class ItemData
{
    public string itemId;
    public int quantity;
}

[System.Serializable]
public class PlanetModificationData
{
    public string planetId;
    public List<TileModification> modifications;
}

[System.Serializable]
public class TileModification
{
    public Vector2Int position;
    public string tileType;
    public bool isDestroyed;
}

[System.Serializable]
public class QuestData
{
    public string questId;
    public int progress;
    public bool isCompleted;
}
#endregion