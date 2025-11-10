using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class OptionsMenu : MonoBehaviour
{
    [Header("Tab System")]
    [SerializeField] private GameObject audioPanel;
    [SerializeField] private GameObject controlsPanel;
    [SerializeField] private GameObject graphicsPanel;

    [SerializeField] private Button audioTabButton;
    [SerializeField] private Button controlsTabButton;
    [SerializeField] private Button graphicsTabButton;

    [Header("Tab Colors")]
    [SerializeField] private Color selectedTabColor = new Color(1f, 0.6f, 0f);
    [SerializeField] private Color normalTabColor = new Color(0.3f, 0.3f, 0.3f);

    [Header("Audio Settings")]
    [SerializeField] private Slider masterVolumeSlider;
    [SerializeField] private Slider sfxVolumeSlider;
    [SerializeField] private Slider musicVolumeSlider;
    [SerializeField] private Slider hitmarkerVolumeSlider;

    [SerializeField] private TextMeshProUGUI masterVolumeText;
    [SerializeField] private TextMeshProUGUI sfxVolumeText;
    [SerializeField] private TextMeshProUGUI musicVolumeText;
    [SerializeField] private TextMeshProUGUI hitmarkerVolumeText;

    [Header("Control Settings")]
    [SerializeField] private Slider mouseSensitivitySlider;
    [SerializeField] private TextMeshProUGUI mouseSensitivityText;
    [SerializeField] private Toggle invertYToggle;

    [Header("Graphics Settings")]
    [SerializeField] private TMP_Dropdown qualityDropdown;
    [SerializeField] private TMP_Dropdown resolutionDropdown;
    [SerializeField] private Toggle fullscreenToggle;

    [Header("Buttons")]
    [SerializeField] private Button resetButton;
    [SerializeField] private Button applyButton;
    [SerializeField] private Button backButton;

    private List<Button> tabButtons = new List<Button>();
    private List<GameObject> panels = new List<GameObject>();
    private Resolution[] resolutions;

    private void Awake()
    {
        InitializeTabs();
        InitializeResolutions();
    }

    private void OnEnable()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        Time.timeScale = 0f;
    }

    private void Start()
    {
        LoadCurrentSettings();
        SetupListeners();
        ShowTab(0);
    }

    private void InitializeTabs()
    {
        if (audioTabButton != null) tabButtons.Add(audioTabButton);
        if (controlsTabButton != null) tabButtons.Add(controlsTabButton);
        if (graphicsTabButton != null) tabButtons.Add(graphicsTabButton);

        if (audioPanel != null) panels.Add(audioPanel);
        if (controlsPanel != null) panels.Add(controlsPanel);
        if (graphicsPanel != null) panels.Add(graphicsPanel);

        for (int i = 0; i < tabButtons.Count; i++)
        {
            int index = i;
            if (tabButtons[i] != null)
            {
                tabButtons[i].onClick.AddListener(() => ShowTab(index));
            }
        }
    }

    private void InitializeResolutions()
    {
        if (resolutionDropdown == null) return;

        resolutions = Screen.resolutions;
        resolutionDropdown.ClearOptions();

        List<string> options = new List<string>();
        int currentResolutionIndex = 0;

        for (int i = 0; i < resolutions.Length; i++)
        {
            string option = resolutions[i].width + " x " + resolutions[i].height + " @ " + resolutions[i].refreshRateRatio.value.ToString("F0") + "Hz";
            options.Add(option);

            if (resolutions[i].width == Screen.currentResolution.width &&
                resolutions[i].height == Screen.currentResolution.height)
            {
                currentResolutionIndex = i;
            }
        }

        resolutionDropdown.AddOptions(options);
        resolutionDropdown.value = currentResolutionIndex;
        resolutionDropdown.RefreshShownValue();
    }

    private void LoadCurrentSettings()
    {
        if (PlayerPreferences.Instance == null || PlayerPreferences.Instance.Data == null)
        {
            Debug.LogWarning("PlayerPreferences not available yet");
            return;
        }

        var prefs = PlayerPreferences.Instance.Data;

        if (masterVolumeSlider != null) masterVolumeSlider.value = prefs.masterVolume;
        if (sfxVolumeSlider != null) sfxVolumeSlider.value = prefs.sfxVolume;
        if (musicVolumeSlider != null) musicVolumeSlider.value = prefs.musicVolume;
        if (hitmarkerVolumeSlider != null) hitmarkerVolumeSlider.value = prefs.hitmarkerVolume;

        if (mouseSensitivitySlider != null) mouseSensitivitySlider.value = prefs.mouseSensitivity;
        if (invertYToggle != null) invertYToggle.isOn = prefs.invertY;

        if (qualityDropdown != null) qualityDropdown.value = prefs.qualityLevel;
        if (fullscreenToggle != null) fullscreenToggle.isOn = prefs.fullscreen;

        UpdateVolumeTexts();
        UpdateSensitivityText();
    }

    private void SetupListeners()
    {
        if (masterVolumeSlider != null) masterVolumeSlider.onValueChanged.AddListener(OnMasterVolumeChanged);
        if (sfxVolumeSlider != null) sfxVolumeSlider.onValueChanged.AddListener(OnSFXVolumeChanged);
        if (musicVolumeSlider != null) musicVolumeSlider.onValueChanged.AddListener(OnMusicVolumeChanged);
        if (hitmarkerVolumeSlider != null) hitmarkerVolumeSlider.onValueChanged.AddListener(OnHitmarkerVolumeChanged);

        if (mouseSensitivitySlider != null) mouseSensitivitySlider.onValueChanged.AddListener(OnMouseSensitivityChanged);
        if (invertYToggle != null) invertYToggle.onValueChanged.AddListener(OnInvertYChanged);

        if (qualityDropdown != null) qualityDropdown.onValueChanged.AddListener(OnQualityChanged);
        if (resolutionDropdown != null) resolutionDropdown.onValueChanged.AddListener(OnResolutionChanged);
        if (fullscreenToggle != null) fullscreenToggle.onValueChanged.AddListener(OnFullscreenChanged);

        if (resetButton != null) resetButton.onClick.AddListener(OnResetClicked);
        if (applyButton != null) applyButton.onClick.AddListener(OnApplyClicked);
        if (backButton != null) backButton.onClick.AddListener(OnBackClicked);
    }

    private void ShowTab(int tabIndex)
    {
        for (int i = 0; i < panels.Count; i++)
        {
            if (panels[i] != null)
            {
                panels[i].SetActive(i == tabIndex);
            }

            if (i < tabButtons.Count && tabButtons[i] != null)
            {
                ColorBlock colors = tabButtons[i].colors;
                colors.normalColor = i == tabIndex ? selectedTabColor : normalTabColor;
                tabButtons[i].colors = colors;

                Image buttonImage = tabButtons[i].GetComponent<Image>();
                if (buttonImage != null)
                {
                    buttonImage.color = i == tabIndex ? selectedTabColor : normalTabColor;
                }
            }
        }
    }

    #region Audio Callbacks

    private void OnMasterVolumeChanged(float value)
    {
        if (PlayerPreferences.Instance != null && PlayerPreferences.Instance.Data != null)
        {
            PlayerPreferences.Instance.Data.masterVolume = value;
        }

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.SetMasterVolume(value);
        }

        UpdateVolumeTexts();
    }

    private void OnSFXVolumeChanged(float value)
    {
        if (PlayerPreferences.Instance != null && PlayerPreferences.Instance.Data != null)
        {
            PlayerPreferences.Instance.Data.sfxVolume = value;
        }

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.SetSFXVolume(value);
        }

        UpdateVolumeTexts();
    }

    private void OnMusicVolumeChanged(float value)
    {
        if (PlayerPreferences.Instance != null && PlayerPreferences.Instance.Data != null)
        {
            PlayerPreferences.Instance.Data.musicVolume = value;
        }

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.SetMusicVolume(value);
        }

        UpdateVolumeTexts();
    }

    private void OnHitmarkerVolumeChanged(float value)
    {
        if (PlayerPreferences.Instance != null && PlayerPreferences.Instance.Data != null)
        {
            PlayerPreferences.Instance.Data.hitmarkerVolume = value;
        }

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.SetHitmarkerVolume(value);
        }

        UpdateVolumeTexts();
    }

    private void UpdateVolumeTexts()
    {
        if (masterVolumeText != null && masterVolumeSlider != null)
            masterVolumeText.text = Mathf.RoundToInt(masterVolumeSlider.value * 100) + "%";

        if (sfxVolumeText != null && sfxVolumeSlider != null)
            sfxVolumeText.text = Mathf.RoundToInt(sfxVolumeSlider.value * 100) + "%";

        if (musicVolumeText != null && musicVolumeSlider != null)
            musicVolumeText.text = Mathf.RoundToInt(musicVolumeSlider.value * 100) + "%";

        if (hitmarkerVolumeText != null && hitmarkerVolumeSlider != null)
            hitmarkerVolumeText.text = Mathf.RoundToInt(hitmarkerVolumeSlider.value * 100) + "%";
    }

    #endregion

    #region Control Callbacks

    private void OnMouseSensitivityChanged(float value)
    {
        if (PlayerPreferences.Instance != null && PlayerPreferences.Instance.Data != null)
        {
            PlayerPreferences.Instance.Data.mouseSensitivity = value;
        }
        UpdateSensitivityText();
    }

    private void OnInvertYChanged(bool value)
    {
        if (PlayerPreferences.Instance != null && PlayerPreferences.Instance.Data != null)
        {
            PlayerPreferences.Instance.Data.invertY = value;
        }
    }

    private void UpdateSensitivityText()
    {
        if (mouseSensitivityText != null && mouseSensitivitySlider != null)
        {
            mouseSensitivityText.text = mouseSensitivitySlider.value.ToString("F2");
        }
    }

    #endregion

    #region Graphics Callbacks

    private void OnQualityChanged(int index)
    {
        if (PlayerPreferences.Instance != null && PlayerPreferences.Instance.Data != null)
        {
            PlayerPreferences.Instance.Data.qualityLevel = index;
        }
        QualitySettings.SetQualityLevel(index, true);
    }

    private void OnResolutionChanged(int index)
    {
        if (resolutions == null || index >= resolutions.Length) return;

        Resolution resolution = resolutions[index];

        if (PlayerPreferences.Instance != null && PlayerPreferences.Instance.Data != null)
        {
            PlayerPreferences.Instance.Data.resolutionWidth = resolution.width;
            PlayerPreferences.Instance.Data.resolutionHeight = resolution.height;
        }

        Screen.SetResolution(resolution.width, resolution.height,
            PlayerPreferences.Instance != null && PlayerPreferences.Instance.Data != null ?
            PlayerPreferences.Instance.Data.fullscreen : Screen.fullScreen);
    }

    private void OnFullscreenChanged(bool value)
    {
        if (PlayerPreferences.Instance != null && PlayerPreferences.Instance.Data != null)
        {
            PlayerPreferences.Instance.Data.fullscreen = value;
        }
        Screen.fullScreen = value;
    }

    #endregion

    #region Button Callbacks

    private void OnResetClicked()
    {
        if (PlayerPreferences.Instance != null)
        {
            PlayerPreferences.Instance.ResetToDefaults();
        }

        if (InputRebindManager.Instance != null)
        {
            InputRebindManager.Instance.ResetAllBindings();
        }

        LoadCurrentSettings();
    }

    private void OnApplyClicked()
    {
        if (PlayerPreferences.Instance != null)
        {
            PlayerPreferences.Instance.SavePreferences();
            Debug.Log("Settings saved!");
        }
    }

    private void OnBackClicked()
    {
        if (PlayerPreferences.Instance != null)
        {
            PlayerPreferences.Instance.SavePreferences();
        }

        UnityEngine.SceneManagement.Scene activeScene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
        bool isInMainMenu = activeScene.name == "MainMenu" || activeScene.name.Contains("Menu");

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 1f;

        UnityEngine.SceneManagement.SceneManager.UnloadSceneAsync("OptionsScene");

        if (!isInMainMenu)
        {
            StartCoroutine(RelockCursorAfterDelay());
        }
    }

    private System.Collections.IEnumerator RelockCursorAfterDelay()
    {
        yield return new WaitForSecondsRealtime(0.1f);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    #endregion
}