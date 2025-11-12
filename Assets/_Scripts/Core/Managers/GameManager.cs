using UnityEngine;
using Cysharp.Threading.Tasks;
using System;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    #region Game State
    public enum GameState
    {
        MainMenu,
        SpaceExploration,
        PlanetExploration,
        InGameMenu,
        Loading
    }

    [Header("Game State")]
    [SerializeField] private GameState currentState = GameState.MainMenu;

    public GameState CurrentState => currentState;
    #endregion

    #region Current Planet
    private PlanetData currentPlanet;
    public PlanetData CurrentPlanet => currentPlanet;
    #endregion

    #region Nearby Planet (NOUVEAU)
    private PlanetData nearbyPlanet;

    public void SetNearbyPlanet(PlanetData planet)
    {
        nearbyPlanet = planet;
        Debug.Log($"Nearby planet: {planet.planetName}");
    }

    public void ClearNearbyPlanet()
    {
        nearbyPlanet = null;
    }

    public PlanetData GetNearbyPlanet()
    {
        return nearbyPlanet;
    }
    #endregion

    #region Events
    public event Action<GameState> OnGameStateChanged;
    public event Action<PlanetData> OnPlanetEntered;
    public event Action OnPlanetExited;
    #endregion

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            Debug.Log($"GameManager initialized for {Application.productName}");
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private async void Start()
    {
        // petit délai pour que tout le monde (CameraManager, ShipController, etc.) soit prêt
        await Cysharp.Threading.Tasks.UniTask.Delay(200);
        OnGameStateChanged?.Invoke(currentState);
    }



    #region State Management
    public void SetGameState(GameState newState)
    {
        if (currentState == newState)
            return;

        currentState = newState;
        OnGameStateChanged?.Invoke(newState);

        Debug.Log($"Game state changed to: {newState}");
    }
    #endregion

    #region Planet Management
    public void EnterPlanet(PlanetData planet)
    {
        if (planet == null)
        {
            Debug.LogError("Cannot enter null planet!");
            return;
        }

        currentPlanet = planet;
        SetGameState(GameState.PlanetExploration);
        OnPlanetEntered?.Invoke(planet);

        Debug.Log($"Entering planet: {planet.planetName}");

        LoadPlanetScene(planet).Forget();
    }

    public void ExitPlanet()
    {
        if (currentPlanet == null)
        {
            Debug.LogWarning("No planet to exit from!");
            return;
        }

        Debug.Log($"Exiting planet: {currentPlanet.planetName}");

        currentPlanet = null;
        SetGameState(GameState.SpaceExploration);
        OnPlanetExited?.Invoke();

        LoadSpaceScene().Forget();
    }
    #endregion

    #region Scene Loading
    private async UniTaskVoid LoadPlanetScene(PlanetData planet)
    {
        if (GameSceneManager.Instance == null)
        {
            Debug.LogError("GameSceneManager not found!");
            return;
        }

        SetGameState(GameState.Loading);

        await GameSceneManager.Instance.LoadPlanetExploration();

        if (PlanetGenerator.Instance != null)
        {
            PlanetGenerator.Instance.GeneratePlanet(planet);
        }

        SetGameState(GameState.PlanetExploration);
    }

    private async UniTaskVoid LoadSpaceScene()
    {
        if (GameSceneManager.Instance == null)
        {
            Debug.LogError("GameSceneManager not found!");
            return;
        }

        SetGameState(GameState.Loading);

        await GameSceneManager.Instance.LoadSpaceExploration();

        SetGameState(GameState.SpaceExploration);
    }
    #endregion

    #region Pause/Menu
    public void PauseGame()
    {
        Time.timeScale = 0f;
        SetGameState(GameState.InGameMenu);
    }

    public void ResumeGame()
    {
        Time.timeScale = 1f;

        if (currentPlanet != null)
        {
            SetGameState(GameState.PlanetExploration);
        }
        else
        {
            SetGameState(GameState.SpaceExploration);
        }
    }

    public void QuitToMainMenu()
    {
        Time.timeScale = 1f;
        currentPlanet = null;

        if (GameSceneManager.Instance != null)
        {
            GameSceneManager.Instance.LoadMainMenu().Forget();
        }

        SetGameState(GameState.MainMenu);
    }
    #endregion
}