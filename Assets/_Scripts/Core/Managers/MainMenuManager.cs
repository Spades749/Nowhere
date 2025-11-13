using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Cysharp.Threading.Tasks;

public class MainMenuManager : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Button newGameButton;
    [SerializeField] private Button continueButton;
    [SerializeField] private Button newSeedButton;
    [SerializeField] private Button optionsButton;
    [SerializeField] private Button quitButton;

    [Header("Seed Display")]
    [SerializeField] private TextMeshProUGUI currentSeedText;
    [SerializeField] private GameObject seedPanel;

    [Header("Optional: Custom Seed Input")]
    [SerializeField] private TMP_InputField customSeedInput;
    [SerializeField] private Button generateWithCustomSeedButton;

    private void Start()
    {
        SetupButtons();
        UpdateSeedDisplay();
        CheckContinueButton();
    }

    private void SetupButtons()
    {
        if (newGameButton != null)
        {
            newGameButton.onClick.AddListener(OnNewGameClicked);
        }

        if (continueButton != null)
        {
            continueButton.onClick.AddListener(OnContinueClicked);
        }

        if (newSeedButton != null)
        {
            newSeedButton.onClick.AddListener(OnNewSeedClicked);
        }

        if (optionsButton != null)
        {
            optionsButton.onClick.AddListener(OnOptionsClicked);
        }

        if (quitButton != null)
        {
            quitButton.onClick.AddListener(OnQuitClicked);
        }

        if (generateWithCustomSeedButton != null)
        {
            generateWithCustomSeedButton.onClick.AddListener(OnGenerateWithCustomSeedClicked);
        }
    }

    #region Button Callbacks

    private void OnNewGameClicked()
    {
        Debug.Log("New Game clicked");
        StartNewGame().Forget();
    }

    private void OnContinueClicked()
    {
        Debug.Log("Continue clicked");
        ContinueGame().Forget();
    }

    private void OnNewSeedClicked()
    {
        Debug.Log("New Seed clicked");
        GenerateNewSeedAndStart().Forget();
    }

    private void OnOptionsClicked()
    {
        Debug.Log("Options clicked");

        if (GameSceneManager.Instance != null)
        {
            GameSceneManager.Instance.LoadOptions().Forget();
        }
    }

    private void OnQuitClicked()
    {
        Debug.Log("Quit clicked");
        QuitGame();
    }

    private void OnGenerateWithCustomSeedClicked()
    {
        if (customSeedInput != null && !string.IsNullOrEmpty(customSeedInput.text))
        {
            GenerateCustomSeedAndStart(customSeedInput.text.ToUpper()).Forget();
        }
        else
        {
            Debug.LogWarning("Please enter a seed!");
        }
    }

    #endregion

    #region Game Actions

    private async UniTaskVoid StartNewGame()
    {
        if (UniverseManager.Instance != null)
        {
            if (string.IsNullOrEmpty(UniverseManager.Instance.UniverseSeed))
            {
                UniverseManager.Instance.GenerateNewUniverseSeed();
            }
        }

        if (GameSceneManager.Instance != null)
        {
            await GameSceneManager.Instance.LoadSpaceExploration();
        }

        if (GameManager.Instance != null)
        {
            GameManager.Instance.SetGameState(GameManager.GameState.SpaceExploration);
        }
    }

    private async UniTaskVoid GenerateNewSeedAndStart()
    {
        if (UniverseManager.Instance != null)
        {
            UniverseManager.Instance.GenerateNewUniverseSeed();
            Debug.Log($"New seed generated: {UniverseManager.Instance.UniverseSeed}");
        }

        UpdateSeedDisplay();

        await UniTask.Delay(500);

        if (GameSceneManager.Instance != null)
        {
            await GameSceneManager.Instance.LoadSpaceExploration();
        }

        if (GameManager.Instance != null)
        {
            GameManager.Instance.SetGameState(GameManager.GameState.SpaceExploration);
        }
    }

    private async UniTaskVoid GenerateCustomSeedAndStart(string customSeed)
    {
        if (UniverseManager.Instance != null)
        {
            UniverseManager.Instance.SetUniverseSeed(customSeed);
            Debug.Log($"Custom seed set: {customSeed}");
        }

        UpdateSeedDisplay();

        await UniTask.Delay(500);

        if (GameSceneManager.Instance != null)
        {
            await GameSceneManager.Instance.LoadSpaceExploration();
        }

        if (GameManager.Instance != null)
        {
            GameManager.Instance.SetGameState(GameManager.GameState.SpaceExploration);
        }
    }

    private async UniTaskVoid ContinueGame()
    {
        if (SaveManager.Instance != null)
        {
            bool success = await SaveManager.Instance.LoadGame("autosave");

            if (success)
            {
                if (GameSceneManager.Instance != null)
                {
                    await GameSceneManager.Instance.LoadSpaceExploration();
                }

                if (GameManager.Instance != null)
                {
                    GameManager.Instance.SetGameState(GameManager.GameState.SpaceExploration);
                }
            }
            else
            {
                Debug.LogWarning("No save file found, starting new game instead");
                StartNewGame().Forget();
            }
        }
    }

    private void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    #endregion

    #region UI Updates

    private void UpdateSeedDisplay()
    {
        if (currentSeedText != null && UniverseManager.Instance != null)
        {
            currentSeedText.text = $"Current Seed: {UniverseManager.Instance.UniverseSeed}";
        }
    }

    private void CheckContinueButton()
    {
        if (continueButton != null && SaveManager.Instance != null)
        {
            bool hasSave = SaveManager.Instance.SaveExists("autosave");
            continueButton.interactable = hasSave;

            if (!hasSave)
            {
                var colors = continueButton.colors;
                colors.disabledColor = new Color(0.5f, 0.5f, 0.5f, 0.5f);
                continueButton.colors = colors;
            }
        }
    }

    #endregion

    #region Optional: Toggle Seed Panel

    public void ToggleSeedPanel()
    {
        if (seedPanel != null)
        {
            seedPanel.SetActive(!seedPanel.activeSelf);
        }
    }

    public void ShowSeedPanel()
    {
        if (seedPanel != null)
        {
            seedPanel.SetActive(true);
            UpdateSeedDisplay();
        }
    }

    public void HideSeedPanel()
    {
        if (seedPanel != null)
        {
            seedPanel.SetActive(false);
        }
    }

    #endregion
}