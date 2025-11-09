using UnityEngine;
using UnityEngine.InputSystem;
using Cysharp.Threading.Tasks;

public class InGameMenu : MonoBehaviour
{
    private static float lastToggleTime = 0f;
    private static float toggleCooldown = 0.3f;

    private PlayerInput playerInput;
    private InputAction pauseAction;

    private void Awake()
    {
        playerInput = FindObjectOfType<PlayerInput>();
        if (playerInput != null)
        {
            pauseAction = playerInput.actions["Pause"];
        }
    }

    private void OnEnable()
    {
        if (pauseAction != null)
        {
            pauseAction.performed += OnPausePerformed;
            pauseAction.Enable();
        }
    }

    private void OnDisable()
    {
        if (pauseAction != null)
        {
            pauseAction.performed -= OnPausePerformed;
            pauseAction.Disable();
        }
    }

    private void OnPausePerformed(InputAction.CallbackContext context)
    {
        if (Time.unscaledTime - lastToggleTime > toggleCooldown)
        {
            ToggleInGameMenu();
            lastToggleTime = Time.unscaledTime;
        }
    }

    private void ToggleInGameMenu()
    {
        if (IsInGameMenuOpen())
        {
            CloseInGameMenu();
        }
        else
        {
            OpenInGameMenu();
        }
    }

    private bool IsInGameMenuOpen()
    {
        UnityEngine.SceneManagement.Scene inGameMenuScene =
            UnityEngine.SceneManagement.SceneManager.GetSceneByName("InGameMenu");
        return inGameMenuScene.isLoaded;
    }

    public void OpenInGameMenu()
    {
        if (!IsInGameMenuOpen())
        {
            LoadInGameMenuCoroutine().Forget();
        }
    }

    private async UniTaskVoid LoadInGameMenuCoroutine()
    {
        var loadOperation = UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(
            "InGameMenu",
            UnityEngine.SceneManagement.LoadSceneMode.Additive
        );

        await loadOperation;

        GameManager.Instance.PauseGame();

        // Set canvas sorting order
        Canvas[] canvases = FindObjectsOfType<Canvas>();
        foreach (Canvas canvas in canvases)
        {
            if (canvas.gameObject.scene.name == "InGameMenu")
            {
                canvas.sortingOrder = 100;
            }
        }
    }

    public void CloseInGameMenu()
    {
        if (IsInGameMenuOpen())
        {
            GameManager.Instance.ResumeGame();

            if (SceneManager.instance != null)
            {
                SceneManager.instance.CallSceneUnload("InGameMenu");
            }
        }
    }

    public void OpenOptions()
    {
        Debug.Log("OpenOptions called");

        if (SceneManager.instance != null)
        {
            UnityEngine.SceneManagement.SceneManager.LoadSceneAsync(
                "OptionsMenu",
                UnityEngine.SceneManagement.LoadSceneMode.Additive
            );
        }
    }

    public void ReturnToSpace()
    {
        Debug.Log("=== RETURN TO SPACE ===");

        GameManager.Instance.ExitPlanet();

        // Unload planet scene
        if (SceneManager.instance != null)
        {
            SceneManager.instance.CallSceneUnload("PlanetExploration");
        }

        // Load space scene
        TransitionToSpace().Forget();
    }

    private async UniTaskVoid TransitionToSpace()
    {
        await UniTask.Delay(100);

        if (SceneManager.instance != null)
        {
            SceneManager.instance.CallSceneLoad(
                "SpaceExploration",
                UnityEngine.SceneManagement.LoadSceneMode.Additive
            );
        }

        await UniTask.Delay(100);

        GameManager.Instance.SetGameState(GameManager.GameState.SpaceExploration);
        CloseInGameMenu();
    }

    public void QuitToMainMenu()
    {
        Debug.Log("=== QUIT TO MAIN MENU ===");

        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        // Save game before quitting
        if (SaveManager.Instance != null)
        {
            SaveManager.Instance.SaveGame("autosave").Forget();
        }

        // Unload all game scenes
        UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
    }
}