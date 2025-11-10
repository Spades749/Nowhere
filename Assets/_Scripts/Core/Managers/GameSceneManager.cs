using UnityEngine;
using Cysharp.Threading.Tasks;
using UnityEngine.SceneManagement;

public class GameSceneManager : MonoBehaviour
{
    public static GameSceneManager Instance { get; private set; }

    #region Scene Names
    private const string BOOTSTRAP_SCENE = "Bootstrap";
    private const string MAINMENU_SCENE = "MainMenu";
    private const string SPACE_SCENE = "SpaceExploration";
    private const string PLANET_SCENE = "PlanetExploration";
    private const string INGAME_MENU_SCENE = "InGameMenu";
    private const string OPTIONS_SCENE = "OptionsMenu";
    #endregion

    #region Loading State
    private bool isLoading = false;
    public bool IsLoading => isLoading;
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

        Debug.Log("GameSceneManager initialized");
    }

    #region Load Scenes
    public async UniTask LoadMainMenu()
    {
        await LoadSceneAsync(MAINMENU_SCENE);
    }

    public async UniTask LoadSpaceExploration()
    {
        await LoadSceneAsync(SPACE_SCENE);
    }

    public async UniTask LoadPlanetExploration()
    {
        await LoadSceneAsync(PLANET_SCENE);
    }

    public async UniTask LoadInGameMenu()
    {
        await LoadSceneAsync(INGAME_MENU_SCENE, LoadSceneMode.Additive);
    }

    public async UniTask LoadOptions()
    {
        await LoadSceneAsync(OPTIONS_SCENE);
    }
    #endregion

    #region Core Loading
    private async UniTask LoadSceneAsync(string sceneName, LoadSceneMode mode = LoadSceneMode.Single)
    {
        if (isLoading)
        {
            Debug.LogWarning("Already loading a scene!");
            return;
        }

        isLoading = true;

        try
        {
            AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName, mode);

            if (operation == null)
            {
                Debug.LogError($"Failed to load scene {sceneName}");
                return;
            }

            while (!operation.isDone)
            {
                await UniTask.Yield();
            }

            Debug.Log($"Scene {sceneName} loaded successfully");
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Error loading scene {sceneName}: {e.Message}");
        }
        finally
        {
            isLoading = false;
        }
    }

    public async UniTask UnloadScene(string sceneName)
    {
        try
        {
            AsyncOperation operation = SceneManager.UnloadSceneAsync(sceneName);

            if (operation == null)
            {
                Debug.LogError($"Failed to unload scene {sceneName}");
                return;
            }

            while (!operation.isDone)
            {
                await UniTask.Yield();
            }

            Debug.Log($"Scene {sceneName} unloaded successfully");
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Error unloading scene {sceneName}: {e.Message}");
        }
    }

    public bool IsSceneLoaded(string sceneName)
    {
        for (int i = 0; i < SceneManager.sceneCount; i++)
        {
            Scene scene = SceneManager.GetSceneAt(i);
            if (scene.name == sceneName && scene.isLoaded)
            {
                return true;
            }
        }
        return false;
    }
    #endregion
}