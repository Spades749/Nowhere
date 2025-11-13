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

    private bool isVisible = false;
    private Coroutine fadeCoroutine;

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

        if (canvasGroup == null && interactionPanel != null)
        {
            canvasGroup = interactionPanel.GetComponent<CanvasGroup>();
            if (canvasGroup == null)
            {
                canvasGroup = interactionPanel.AddComponent<CanvasGroup>();
            }
        }

        HideImmediate();
    }

    public void ShowPlanetInteraction(string planetName)
    {
        if (isVisible)
            return;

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
}