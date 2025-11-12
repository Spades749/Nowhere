using UnityEngine;
using UnityEngine.InputSystem;

public class OptionsManager : MonoBehaviour
{
    public static OptionsManager Instance { get; private set; }

    [Header("References")]
    [SerializeField] private Canvas optionsCanvas;
    [SerializeField] private GameObject optionsPanel;
    [SerializeField] private OptionsMenu optionsMenu;

    [Header("Input Action")]
    [SerializeField] private InputActionAsset inputActions;
    private InputAction pauseAction;

    private bool isOpen = false;
    public bool IsOpen => isOpen;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            Debug.Log("OptionsManager initialized");
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        CloseOptions();
        SetupInput();
    }

    private void SetupInput()
    {
        if (inputActions == null)
        {
            Debug.LogError("InputActionAsset not assigned to OptionsManager!");
            return;
        }

        pauseAction = inputActions.FindAction("Pause");

        if (pauseAction == null)
        {
            Debug.LogError("Pause action not found in InputActionAsset!");
            return;
        }

        pauseAction.Enable();
        pauseAction.performed += OnPausePerformed;
    }

    private void OnPausePerformed(InputAction.CallbackContext context)
    {
        if (isOpen)
        {
            Debug.Log("OptionsManager: Closing options with Escape");
            CloseOptions();
            return;
        }

        if (IsInMainMenu())
        {
            Debug.Log("OptionsManager: In MainMenu, opening options");
            OpenOptions();
            return;
        }
    }

    public void OpenOptions()
    {
        Debug.Log("=== OPENING OPTIONS ===");

        if (optionsPanel != null)
        {
            optionsPanel.SetActive(true);
            isOpen = true;
            Time.timeScale = 0f;
            Debug.Log("Options opened");
        }
        else
        {
            Debug.LogError("OptionsPanel is NULL!");
        }
    }

    public void CloseOptions()
    {
        if (optionsPanel != null)
        {
            optionsPanel.SetActive(false);
            isOpen = false;
            Time.timeScale = 1f;
            Debug.Log("Options closed");
        }
    }

    public void ToggleOptions()
    {
        if (isOpen)
        {
            CloseOptions();
        }
        else
        {
            OpenOptions();
        }
    }

    private bool IsInMainMenu()
    {
        UnityEngine.SceneManagement.Scene activeScene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();

        bool inMenu = activeScene.name == "MainMenu" ||
                      activeScene.name == "Bootstrap" ||
                      activeScene.name.ToLower().Contains("menu");

        Debug.Log($"IsInMainMenu: {activeScene.name} → {inMenu}");
        return inMenu;
    }

    private void OnDestroy()
    {
        if (pauseAction != null)
        {
            pauseAction.performed -= OnPausePerformed;
            pauseAction.Disable();
        }
    }
}