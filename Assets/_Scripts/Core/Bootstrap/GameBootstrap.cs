using UnityEngine;
using UnityEngine.SceneManagement;
using Cysharp.Threading.Tasks;

public class GameBootstrap : MonoBehaviour
{
    [Header("Scene Configuration")]
    [SerializeField] private string mainMenuSceneName = "MainMenu";
    [SerializeField] private bool autoLoadMainMenu = true;

    [Header("Game Settings")]
    [SerializeField] private int targetFrameRate = 240;
    [SerializeField] private bool vSyncEnabled = true;

    [Header("Core Managers (DontDestroyOnLoad)")]
    [SerializeField] private GameObject gameManagerPrefab;
    [SerializeField] private GameObject universeManagerPrefab;
    [SerializeField] private GameObject saveManagerPrefab;
    [SerializeField] private GameObject gameSceneManagerPrefab;
    [SerializeField] private GameObject cameraManagerPrefab;
    [SerializeField] private GameObject spaceBackgroundManagerPrefab;

    [Header("UI Managers")]
    [SerializeField] private GameObject optionsCanvasPrefab;
    [SerializeField] private GameObject inGameMenuManagerPrefab;

    private bool isInitialized = false;

    private void Awake()
    {
        InitializeGameSettings();
        InitializeManagers();
    }

    private void Start()
    {
        if (autoLoadMainMenu)
        {
            LoadMainMenuWithLoading().Forget();
        }
    }

    private void InitializeGameSettings()
    {
        Application.targetFrameRate = targetFrameRate;
        QualitySettings.vSyncCount = vSyncEnabled ? 1 : 0;

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        Debug.Log("GameBootstrap: Settings initialized");
    }

    private void InitializeManagers()
    {
        // PlayerPreferences
        if (PlayerPreferences.Instance == null)
        {
            Debug.LogError("GameBootstrap: PlayerPreferences failed!");
        }

        // GameManager
        if (gameManagerPrefab != null && GameManager.Instance == null)
        {
            Instantiate(gameManagerPrefab);
            Debug.Log("GameBootstrap: GameManager instantiated");
        }

        // UniverseManager
        if (universeManagerPrefab != null && UniverseManager.Instance == null)
        {
            Instantiate(universeManagerPrefab);
            Debug.Log("GameBootstrap: UniverseManager instantiated");
        }

        // SaveManager
        if (saveManagerPrefab != null && SaveManager.Instance == null)
        {
            Instantiate(saveManagerPrefab);
            Debug.Log("GameBootstrap: SaveManager instantiated");
        }

        // GameSceneManager
        if (gameSceneManagerPrefab != null && GameSceneManager.Instance == null)
        {
            Instantiate(gameSceneManagerPrefab);
            Debug.Log("GameBootstrap: GameSceneManager instantiated");
        }
        else if (gameSceneManagerPrefab == null)
        {
            Debug.LogError("GameBootstrap: GameSceneManager prefab not assigned!");
        }

        // CameraManager
        if (cameraManagerPrefab != null && CameraManager.Instance == null)
        {
            Instantiate(cameraManagerPrefab);
            Debug.Log("GameBootstrap: CameraManager instantiated");
        }
        else if (cameraManagerPrefab == null)
        {
            Debug.LogWarning("GameBootstrap: CameraManager prefab not assigned!");
        }

        // SpaceBackgroundManager
        if (spaceBackgroundManagerPrefab != null && SpaceBackgroundManager.Instance == null)
        {
            Instantiate(spaceBackgroundManagerPrefab);
            Debug.Log("GameBootstrap: SpaceBackgroundManager instantiated");
        }
        else if (spaceBackgroundManagerPrefab == null)
        {
            Debug.LogWarning("GameBootstrap: SpaceBackgroundManager prefab not assigned!");
        }

        // OptionsCanvas
        if (optionsCanvasPrefab != null && OptionsManager.Instance == null)
        {
            Instantiate(optionsCanvasPrefab);
            Debug.Log("GameBootstrap: OptionsCanvas instantiated");
        }

        // InGameMenuManager
        if (inGameMenuManagerPrefab != null && InGameMenuManager.Instance == null)
        {
            Instantiate(inGameMenuManagerPrefab);
            Debug.Log("GameBootstrap: InGameMenuManager instantiated");
        }

        isInitialized = true;
    }

    private async UniTaskVoid LoadMainMenuWithLoading()
    {
        await UniTask.WaitUntil(() => isInitialized);

        if (GameSceneManager.Instance == null)
        {
            Debug.LogError("Cannot load MainMenu: GameSceneManager is null");
            return;
        }

        if (GameSceneManager.Instance.IsSceneLoaded(mainMenuSceneName))
        {
            Debug.LogWarning($"MainMenu already loaded");
            return;
        }

        Debug.Log($"Loading MainMenu: {mainMenuSceneName}");

        var loadOp = SceneManager.LoadSceneAsync(
            mainMenuSceneName,
            LoadSceneMode.Additive
        );

        await loadOp;

        Debug.Log("MainMenu loaded!");
    }
}