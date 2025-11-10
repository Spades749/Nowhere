using UnityEngine;
using System.IO;
using System.Collections.Generic;

public class PlayerPreferences : MonoBehaviour
{
    private static PlayerPreferences instance;
    public static PlayerPreferences Instance
    {
        get
        {
            if (instance == null)
            {
                GameObject go = new GameObject("PlayerPreferences");
                instance = go.AddComponent<PlayerPreferences>();
                DontDestroyOnLoad(go);
                instance.Initialize();
            }
            return instance;
        }
    }

    [System.Serializable]
    public class PreferencesData
    {
        // Audio
        public float masterVolume = 1f;
        public float sfxVolume = 1f;
        public float musicVolume = 1f;
        public float hitmarkerVolume = 1f;

        // Controls
        public float mouseSensitivity = 1f;
        public bool invertY = false;
        public Dictionary<string, string> keyBindings = new Dictionary<string, string>();

        // Graphics
        public bool fullscreen = true;
        public int resolutionWidth = 1920;
        public int resolutionHeight = 1080;
        public int qualityLevel = 2;

        // Game Progress
        public string currentUniverseSeed = "";
        public int totalPlanetsVisited = 0;
        public float totalPlayTime = 0f;

        // Ship Progress
        public int shipSpeedLevel = 1;
        public int shipStorageLevel = 1;
        public int shipScannerLevel = 1;
    }

    private PreferencesData data;
    private string savePath;

    public PreferencesData Data => data;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
            Initialize();
        }
        else if (instance != this)
        {
            Destroy(gameObject);
        }
    }

    private void Initialize()
    {
        string appDataPath = System.Environment.GetFolderPath(
            System.Environment.SpecialFolder.ApplicationData
        );
        string gameFolderPath = Path.Combine(
            appDataPath,
            Application.companyName,
            Application.productName
        );

        if (!Directory.Exists(gameFolderPath))
        {
            Directory.CreateDirectory(gameFolderPath);
        }

        savePath = Path.Combine(gameFolderPath, "preferences.json");
        LoadPreferences();
    }

    public void LoadPreferences()
    {
        if (File.Exists(savePath))
        {
            try
            {
                string json = File.ReadAllText(savePath);
                data = JsonUtility.FromJson<PreferencesData>(json);

                if (data.keyBindings == null)
                {
                    data.keyBindings = new Dictionary<string, string>();
                }

                ApplySettings();
                Debug.Log($"Preferences loaded from: {savePath}");
            }
            catch (System.Exception e)
            {
                Debug.LogError($"Failed to load preferences: {e.Message}");
                CreateDefaultPreferences();
            }
        }
        else
        {
            CreateDefaultPreferences();
        }
    }

    public void SavePreferences()
    {
        try
        {
            string json = JsonUtility.ToJson(data, true);
            File.WriteAllText(savePath, json);
            Debug.Log($"Preferences saved to: {savePath}");
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Failed to save preferences: {e.Message}");
        }
    }

    public void LoadData(PlayerData loadedData)
    {
        if (loadedData == null)
        {
            Debug.LogWarning("Attempted to load null PlayerData!");
            return;
        }

        data.masterVolume = loadedData.masterVolume;
        data.sfxVolume = loadedData.sfxVolume;
        data.musicVolume = loadedData.musicVolume;
        data.hitmarkerVolume = loadedData.hitmarkerVolume;
        data.mouseSensitivity = loadedData.mouseSensitivity;
        data.invertY = loadedData.invertY;
        data.fullscreen = loadedData.fullscreen;
        data.resolutionWidth = loadedData.resolutionWidth;
        data.resolutionHeight = loadedData.resolutionHeight;
        data.qualityLevel = loadedData.qualityLevel;
        data.currentUniverseSeed = loadedData.currentUniverseSeed;
        data.totalPlanetsVisited = loadedData.totalPlanetsVisited;
        data.totalPlayTime = loadedData.totalPlayTime;
        data.shipSpeedLevel = loadedData.shipSpeedLevel;
        data.shipStorageLevel = loadedData.shipStorageLevel;
        data.shipScannerLevel = loadedData.shipScannerLevel;

        ApplySettings();
        SavePreferences();

        Debug.Log("Player preferences loaded from save data");
    }

    private void CreateDefaultPreferences()
    {
        data = new PreferencesData();
        data.resolutionWidth = Screen.currentResolution.width;
        data.resolutionHeight = Screen.currentResolution.height;
        data.keyBindings = new Dictionary<string, string>();
        ApplySettings();
        SavePreferences();
        Debug.Log("Default preferences created");
    }

    private void ApplySettings()
    {
        QualitySettings.SetQualityLevel(data.qualityLevel, true);
        Screen.SetResolution(data.resolutionWidth, data.resolutionHeight, data.fullscreen);
    }

    #region Audio Settings
    public void SetMasterVolume(float volume)
    {
        data.masterVolume = Mathf.Clamp01(volume);
    }

    public void SetSFXVolume(float volume)
    {
        data.sfxVolume = Mathf.Clamp01(volume);
    }

    public void SetMusicVolume(float volume)
    {
        data.musicVolume = Mathf.Clamp01(volume);
    }

    public void SetHitmarkerVolume(float volume)
    {
        data.hitmarkerVolume = Mathf.Clamp01(volume);
    }
    #endregion

    #region Control Settings
    public void SetMouseSensitivity(float sensitivity)
    {
        data.mouseSensitivity = Mathf.Clamp(sensitivity, 0.1f, 5f);
    }

    public void SetInvertY(bool invert)
    {
        data.invertY = invert;
    }

    public void SetKeyBinding(string actionName, string bindingPath)
    {
        if (data.keyBindings == null)
        {
            data.keyBindings = new Dictionary<string, string>();
        }

        data.keyBindings[actionName] = bindingPath;
        SavePreferences();
    }

    public string GetKeyBinding(string actionName)
    {
        if (data.keyBindings != null && data.keyBindings.ContainsKey(actionName))
        {
            return data.keyBindings[actionName];
        }
        return null;
    }
    #endregion

    #region Graphics Settings
    public void SetFullscreen(bool fullscreen)
    {
        data.fullscreen = fullscreen;
        Screen.fullScreen = fullscreen;
    }

    public void SetResolution(int width, int height)
    {
        data.resolutionWidth = width;
        data.resolutionHeight = height;
        Screen.SetResolution(width, height, data.fullscreen);
    }

    public void SetQualityLevel(int level)
    {
        data.qualityLevel = Mathf.Clamp(level, 0, QualitySettings.names.Length - 1);
        QualitySettings.SetQualityLevel(data.qualityLevel, true);
    }
    #endregion

    #region Game Progress
    public void SetCurrentUniverseSeed(string seed)
    {
        data.currentUniverseSeed = seed;
        SavePreferences();
    }

    public void IncrementPlanetsVisited()
    {
        data.totalPlanetsVisited++;
        SavePreferences();
    }

    public void AddPlayTime(float time)
    {
        data.totalPlayTime += time;
    }

    public void UpgradeShipSpeed()
    {
        data.shipSpeedLevel++;
        SavePreferences();
    }

    public void UpgradeShipStorage()
    {
        data.shipStorageLevel++;
        SavePreferences();
    }

    public void UpgradeShipScanner()
    {
        data.shipScannerLevel++;
        SavePreferences();
    }
    #endregion

    public void ResetToDefaults()
    {
        CreateDefaultPreferences();
        Debug.Log("Preferences reset to defaults");
    }

    public void DeleteSaveFile()
    {
        if (File.Exists(savePath))
        {
            File.Delete(savePath);
            Debug.Log("Save file deleted");
        }
    }
}