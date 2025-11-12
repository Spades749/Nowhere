using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using Cysharp.Threading.Tasks;

public class InGameMenu : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private GameObject menuPanel;
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button optionsButton;
    [SerializeField] private Button quitButton;

    [Header("Input")]
    [SerializeField] private InputActionAsset inputActions;
    private InputAction pauseAction;

    private void Start()
    {
        if (menuPanel != null)
        {
            menuPanel.SetActive(false);
        }

        if (resumeButton != null)
        {
            resumeButton.onClick.AddListener(OnResumeClicked);
        }

        if (optionsButton != null)
        {
            optionsButton.onClick.AddListener(OnOptionsClicked);
        }

        if (quitButton != null)
        {
            quitButton.onClick.AddListener(OnQuitClicked);
        }

        SetupInput();
    }

    private void SetupInput()
    {
        if (inputActions == null)
        {
            Debug.LogError("InputActionAsset not assigned to InGameMenu!");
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
        if (OptionsManager.Instance != null && OptionsManager.Instance.IsOpen)
        {
            return;
        }

        ToggleMenu();
    }

    private void ToggleMenu()
    {
        if (menuPanel != null)
        {
            bool isActive = !menuPanel.activeSelf;
            menuPanel.SetActive(isActive);

            if (GameManager.Instance != null)
            {
                if (isActive)
                {
                    GameManager.Instance.PauseGame();
                }
                else
                {
                    GameManager.Instance.ResumeGame();
                }
            }
        }
    }

    private void OnResumeClicked()
    {
        ToggleMenu();
    }

    private void OnOptionsClicked()
    {
        if (OptionsManager.Instance != null)
        {
            OptionsManager.Instance.OpenOptions();

            if (menuPanel != null)
            {
                menuPanel.SetActive(false);
            }
        }
    }

    private void OnQuitClicked()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.QuitToMainMenu();
        }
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