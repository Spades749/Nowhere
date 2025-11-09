using UnityEngine;
using System;
using Cysharp.Threading.Tasks;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    #region Events
    public event Action<GameState> OnGameStateChanged;
    public event Action OnGamePaused;
    public event Action OnGameResumed;
    #endregion

    #region Game State
    public enum GameState
    {
        MainMenu,
        SpaceExploration,
        PlanetExploration,
        Paused,
        Transition
    }

    [Header("Game State")]
    [SerializeField] private GameState currentState = GameState.MainMenu;
    public GameState CurrentState => currentState;
    #endregion

    #region Current Context
    [Header("Current Context")]
    [SerializeField] private PlanetData currentPlanet;
    [SerializeField] private ShipStats playerShip;

    public PlanetData CurrentPlanet => currentPlanet;
    public ShipStats PlayerShip => playerShip;
    #endregion

    #region Music
    [Header("Music")]
    [SerializeField] private AudioClip spaceMusic;
    [SerializeField] private AudioClip planetMusic;
    [SerializeField] private bool playMusicOnStart = true;
    private bool musicStarted = false;
    #endregion

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            Debug.Log("GameManager initialized for Nowhere");
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        if (playMusicOnStart && spaceMusic != null)
        {
            StartMusicWhenReady().Forget();
        }
    }

    private async UniTaskVoid StartMusicWhenReady()
    {
        await UniTask.WaitUntil(() => AudioManager.Instance != null);

        if (AudioManager.Instance != null && !musicStarted)
        {
            AudioManager.Instance.PlayMusic(spaceMusic);
            musicStarted = true;
            Debug.Log("Space music started!");
        }
    }

    #region Game State Management
    public void SetGameState(GameState newState)
    {
        if (currentState == newState)
            return;

        GameState previousState = currentState;
        currentState = newState;

        switch (newState)
        {
            case GameState.MainMenu:
                Time.timeScale = 1f;
                Cursor.visible = true;
                Cursor.lockState = CursorLockMode.None;
                break;

            case GameState.SpaceExploration:
                Time.timeScale = 1f;
                Cursor.visible = false;
                Cursor.lockState = CursorLockMode.Locked;

                if (previousState != GameState.PlanetExploration)
                {
                    PlaySpaceMusic();
                }
                break;

            case GameState.PlanetExploration:
                Time.timeScale = 1f;
                Cursor.visible = false;
                Cursor.lockState = CursorLockMode.Locked;
                PlayPlanetMusic();
                break;

            case GameState.Paused:
                Time.timeScale = 0f;
                Cursor.visible = true;
                Cursor.lockState = CursorLockMode.None;
                OnGamePaused?.Invoke();
                break;

            case GameState.Transition:
                Time.timeScale = 1f;
                Cursor.visible = false;
                Cursor.lockState = CursorLockMode.Locked;
                break;
        }

        OnGameStateChanged?.Invoke(newState);
        Debug.Log($"GameState changed: {previousState} -> {newState}");
    }

    public void PauseGame()
    {
        if (currentState == GameState.SpaceExploration ||
            currentState == GameState.PlanetExploration)
        {
            SetGameState(GameState.Paused);
        }
    }

    public void ResumeGame()
    {
        if (currentState == GameState.Paused)
        {
            // Return to previous state (need to track it)
            SetGameState(GameState.SpaceExploration); // Or PlanetExploration
            OnGameResumed?.Invoke();
        }
    }

    public void TogglePause()
    {
        if (currentState == GameState.Paused)
            ResumeGame();
        else if (currentState == GameState.SpaceExploration ||
                 currentState == GameState.PlanetExploration)
            PauseGame();
    }
    #endregion

    #region Planet Context
    public void EnterPlanet(PlanetData planet)
    {
        currentPlanet = planet;
        SetGameState(GameState.Transition);
        Debug.Log($"Entering planet: {planet.planetName}");
    }

    public void ExitPlanet()
    {
        if (currentPlanet != null)
        {
            Debug.Log($"Exiting planet: {currentPlanet.planetName}");
            currentPlanet = null;
        }
        SetGameState(GameState.Transition);
    }
    #endregion

    #region Music Management
    private void PlaySpaceMusic()
    {
        if (spaceMusic != null && AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayMusic(spaceMusic);
        }
    }

    private void PlayPlanetMusic()
    {
        if (planetMusic != null && AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayMusic(planetMusic);
        }
    }
    #endregion

    private void OnDestroy()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.StopMusic();
            musicStarted = false;
        }
    }
}