using UnityEngine;
using UnityEngine.SceneManagement;
using Cysharp.Threading.Tasks;

public class GameBootstrap : MonoBehaviour
{
    [Header("Scene Configuration")]
    [SerializeField] private string mainMenuSceneName = "MainMenu";
    [SerializeField] private bool autoLoadMainMenu = true;

    [Header("Game Settings")]
    [SerializeField] private int targetFrameRate = 60;
    [SerializeField] private bool vSyncEnabled = true;

    [Header("Prefabs")]
    [SerializeField] private GameObject gameManagerPrefab;
    [SerializeField] private GameObject universeManagerPrefab;
    [SerializeField] private GameObject saveManagerPrefab;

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
        // PlayerPreferences (singleton auto-créé)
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

        // UniverseManager (NOUVEAU)
        if (universeManagerPrefab != null && UniverseManager.Instance == null)
        {
            Instantiate(universeManagerPrefab);
            Debug.Log("GameBootstrap: UniverseManager instantiated");
        }

        // SaveManager (NOUVEAU)
        if (saveManagerPrefab != null && SaveManager.Instance == null)
        {
            Instantiate(saveManagerPrefab);
            Debug.Log("GameBootstrap: SaveManager instantiated");
        }

        // SceneManager
        if (SceneManager.instance == null)
        {
            Debug.LogError("GameBootstrap: SceneManager not found!");
        }

        isInitialized = true;
    }

    private async UniTaskVoid LoadMainMenuWithLoading()
    {
        await UniTask.WaitUntil(() => isInitialized);

        if (SceneManager.instance == null)
        {
            Debug.LogError("Cannot load MainMenu: SceneManager is null");
            return;
        }

        if (SceneManager.instance.IsSceneLoaded(mainMenuSceneName))
        {
            Debug.LogWarning($"MainMenu already loaded");
            return;
        }

        Debug.Log($"Loading MainMenu: {mainMenuSceneName}");

        var loadOp = UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(
            mainMenuSceneName,
            LoadSceneMode.Additive
        );

        await loadOp;

        Debug.Log("MainMenu loaded!");
    }
}