using UnityEngine;
using UnityEngine.UI;
using Cysharp.Threading.Tasks; // ✅ AJOUTER CETTE LIGNE

public class InGameMenu : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private GameObject menuPanel;
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button optionsButton;
    [SerializeField] private Button quitButton;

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
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            ToggleMenu();
        }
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
        if (GameSceneManager.Instance != null)
        {
            GameSceneManager.Instance.LoadOptions().Forget();
        }
    }

    private void OnQuitClicked()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.QuitToMainMenu();
        }
    }
}