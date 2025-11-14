using UnityEngine;
using TMPro;
using System.Collections;

public class PlanetInteractionUI : MonoBehaviour
{
    public static PlanetInteractionUI Instance { get; private set; }

    [Header("UI References")]
    [SerializeField] private GameObject interactionPanel;
    [SerializeField] private TextMeshProUGUI planetNameText;
    [SerializeField] private TextMeshProUGUI interactionPromptText;
    [SerializeField] private CanvasGroup canvasGroup;

    [Header("Animation Settings")]
    [SerializeField] private float fadeDuration = 0.3f;

    [Header("UI Configuration")]
    [SerializeField] private bool autoSetupUI = true;
    [SerializeField] private Vector2 panelSize = new Vector2(400, 100);
    [SerializeField] private float panelBottomOffset = 150f;

    private bool isVisible = false;
    private Coroutine fadeCoroutine;
    private Canvas parentCanvas;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        parentCanvas = GetComponent<Canvas>();

        if (autoSetupUI)
        {
            SetupUI();
        }

        if (canvasGroup == null && interactionPanel != null)
        {
            canvasGroup = interactionPanel.GetComponent<CanvasGroup>();
            if (canvasGroup == null)
            {
                canvasGroup = interactionPanel.AddComponent<CanvasGroup>();
                Debug.Log("[PlanetInteractionUI] CanvasGroup added automatically");
            }
        }

        if (!ValidateSetup())
        {
            Debug.LogError("[PlanetInteractionUI] Setup incomplete! Check references in Inspector.");
        }

        HideImmediate();
    }

    private void SetupUI()
    {
        if (parentCanvas != null)
        {
            parentCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            parentCanvas.sortingOrder = 10;
            
            var canvasScaler = parentCanvas.GetComponent<UnityEngine.UI.CanvasScaler>();
            if (canvasScaler != null)
            {
                canvasScaler.uiScaleMode = UnityEngine.UI.CanvasScaler.ScaleMode.ScaleWithScreenSize;
                canvasScaler.referenceResolution = new Vector2(1920, 1080);
                canvasScaler.screenMatchMode = UnityEngine.UI.CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
                canvasScaler.matchWidthOrHeight = 0.5f;
            }
            
            Debug.Log("[PlanetInteractionUI] Canvas configured");
        }
        
        if (interactionPanel == null)
        {
            interactionPanel = new GameObject("PlanetInteractionPanel");
            interactionPanel.transform.SetParent(transform, false);
            
            var rectTransform = interactionPanel.AddComponent<RectTransform>();
            rectTransform.anchorMin = new Vector2(0.5f, 0f);
            rectTransform.anchorMax = new Vector2(0.5f, 0f);
            rectTransform.pivot = new Vector2(0.5f, 0f);
            rectTransform.anchoredPosition = new Vector2(0, panelBottomOffset);
            rectTransform.sizeDelta = panelSize;
            
            var image = interactionPanel.AddComponent<UnityEngine.UI.Image>();
            image.color = new Color(0, 0, 0, 0.7f);

            canvasGroup = interactionPanel.AddComponent<CanvasGroup>();

            Debug.Log("[PlanetInteractionUI] Panel created automatically");
        }
        
        if (planetNameText == null)
        {
            GameObject nameTextObj = new GameObject("PlanetNameText");
            nameTextObj.transform.SetParent(interactionPanel.transform, false);

            var rectTransform = nameTextObj.AddComponent<RectTransform>();
            rectTransform.anchorMin = new Vector2(0, 0.5f);
            rectTransform.anchorMax = new Vector2(1, 1);
            rectTransform.pivot = new Vector2(0.5f, 0.5f);
            rectTransform.offsetMin = new Vector2(10, 0);
            rectTransform.offsetMax = new Vector2(-10, -10);

            planetNameText = nameTextObj.AddComponent<TextMeshProUGUI>();
            planetNameText.text = "Planet Name";
            planetNameText.fontSize = 24;
            planetNameText.alignment = TextAlignmentOptions.Center;
            planetNameText.color = Color.white;
            planetNameText.fontStyle = FontStyles.Bold;

            Debug.Log("[PlanetInteractionUI] PlanetNameText created automatically");
        }
        
        if (interactionPromptText == null)
        {
            GameObject promptTextObj = new GameObject("InteractionPromptText");
            promptTextObj.transform.SetParent(interactionPanel.transform, false);

            var rectTransform = promptTextObj.AddComponent<RectTransform>();
            rectTransform.anchorMin = new Vector2(0, 0);
            rectTransform.anchorMax = new Vector2(1, 0.5f);
            rectTransform.pivot = new Vector2(0.5f, 0.5f);
            rectTransform.offsetMin = new Vector2(10, 10);
            rectTransform.offsetMax = new Vector2(-10, 0);

            interactionPromptText = promptTextObj.AddComponent<TextMeshProUGUI>();
            interactionPromptText.text = "Press [E] to land";
            interactionPromptText.fontSize = 18;
            interactionPromptText.alignment = TextAlignmentOptions.Center;
            interactionPromptText.color = new Color(0, 1, 0); // Vert

            Debug.Log("[PlanetInteractionUI] InteractionPromptText created automatically");
        }
    }

    private bool ValidateSetup()
    {
        bool isValid = true;

        if (interactionPanel == null)
        {
            Debug.LogError("[PlanetInteractionUI] Missing: interactionPanel");
            isValid = false;
        }

        if (planetNameText == null)
        {
            Debug.LogError("[PlanetInteractionUI] Missing: planetNameText");
            isValid = false;
        }

        if (interactionPromptText == null)
        {
            Debug.LogError("[PlanetInteractionUI] Missing: interactionPromptText");
            isValid = false;
        }

        if (canvasGroup == null)
        {
            Debug.LogError("[PlanetInteractionUI] Missing: canvasGroup");
            isValid = false;
        }

        if (isValid)
        {
            Debug.Log("[PlanetInteractionUI] Setup validated successfully ✓");
        }

        return isValid;
    }

    public void ShowPlanetInteraction(string planetName)
    {
        if (isVisible)
            return;

        if (!ValidateSetup())
        {
            Debug.LogError("[PlanetInteractionUI] Cannot show UI - setup incomplete!");
            return;
        }

        if (planetNameText != null)
        {
            planetNameText.text = planetName;
        }

        if (interactionPromptText != null)
        {
            interactionPromptText.text = "Press [E] to land";
        }

        isVisible = true;
        interactionPanel.SetActive(true);

        if (fadeCoroutine != null)
        {
            StopCoroutine(fadeCoroutine);
        }
        fadeCoroutine = StartCoroutine(FadeCanvasGroup(canvasGroup, canvasGroup.alpha, 1f, fadeDuration));

        Debug.Log($"[PlanetInteractionUI] Showing UI for planet: {planetName}");
    }

    public void HidePlanetInteraction()
    {
        if (!isVisible)
            return;

        isVisible = false;

        if (fadeCoroutine != null)
        {
            StopCoroutine(fadeCoroutine);
        }
        fadeCoroutine = StartCoroutine(FadeCanvasGroup(canvasGroup, canvasGroup.alpha, 0f, fadeDuration, () =>
        {
            interactionPanel.SetActive(false);
        }));

        Debug.Log("[PlanetInteractionUI] Hiding UI");
    }

    private void HideImmediate()
    {
        isVisible = false;
        if (canvasGroup != null)
        {
            canvasGroup.alpha = 0f;
        }
        if (interactionPanel != null)
        {
            interactionPanel.SetActive(false);
        }
    }

    private IEnumerator FadeCanvasGroup(CanvasGroup cg, float startAlpha, float targetAlpha, float duration, System.Action onComplete = null)
    {
        if (cg == null)
        {
            Debug.LogError("[PlanetInteractionUI] CanvasGroup is null!");
            yield break;
        }

        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            cg.alpha = Mathf.Lerp(startAlpha, targetAlpha, t);
            yield return null;
        }

        cg.alpha = targetAlpha;
        onComplete?.Invoke();
    }

    public bool IsVisible => isVisible;
    
    [ContextMenu("Test Show UI")]
    private void TestShow()
    {
        ShowPlanetInteraction("Test-Planet-123");
    }

    [ContextMenu("Test Hide UI")]
    private void TestHide()
    {
        HidePlanetInteraction();
    }
}