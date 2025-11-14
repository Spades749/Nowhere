using UnityEngine;
using Cysharp.Threading.Tasks;

public class SpaceBackgroundManager : MonoBehaviour
{
    public static SpaceBackgroundManager Instance { get; private set; }

    [Header("Background Settings")]
    [SerializeField] private Material backgroundMaterial;
    [SerializeField] private Vector2 backgroundSize = new Vector2(100f, 100f);
    [SerializeField] private float backgroundZ = 5f;

    [Header("Parallax")]
    [SerializeField] private float parallaxStrength = 0.3f;
    [SerializeField] private bool enableParallax = true;

    [Header("Colors")]
    [SerializeField] private Color deepSpaceColor = new Color(0.02f, 0.02f, 0.05f, 1f);
    [SerializeField] private Color nebulaColor1 = new Color(0.3f, 0.1f, 0.5f, 1f);
    [SerializeField] private Color nebulaColor2 = new Color(0.1f, 0.3f, 0.6f, 1f);

    [Header("Stars")]
    [SerializeField] private float starDensity = 0.5f;
    [SerializeField] private float starBrightness = 1f;

    [Header("Nebula")]
    [SerializeField] private float nebulaIntensity = 0.5f;
    [SerializeField] private float nebulaTurbulence = 1f;

    [Header("Variant Animation")]
    [SerializeField] private bool enableVariantAnimation = false;

    [Header("Visibility Management")]
    [SerializeField] private bool hideInPlanetMode = true;

    private GameObject backgroundQuad;
    private Material runtimeMaterial;
    private Transform playerTransform;
    private Vector2 lastPlayerPosition;
    private bool isInitialized = false;
    private bool isBackgroundVisible = true;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            
            SubscribeToGameEvents();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        InitializeBackgroundAsync().Forget();
    }

    private void Update()
    {
        if (!isInitialized || !isBackgroundVisible) return;

        if (playerTransform != null && runtimeMaterial != null)
        {
            if (enableParallax)
            {
                UpdateParallax();
            }

            if (enableVariantAnimation)
            {
                SetVariantBasedOnPosition(playerTransform.position);
            }
        }
    }

    private void SubscribeToGameEvents()
    {
        WaitForGameManagerAndSubscribe().Forget();
    }

    private async UniTaskVoid WaitForGameManagerAndSubscribe()
    {
        int maxAttempts = 50;
        int attempts = 0;

        while (attempts < maxAttempts)
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnGameStateChanged += OnGameStateChanged;
                Debug.Log("[SpaceBackgroundManager] Subscribed to GameManager events");
                
                OnGameStateChanged(GameManager.Instance.CurrentState);
                return;
            }

            attempts++;
            await UniTask.Delay(100);
        }

        Debug.LogWarning("[SpaceBackgroundManager] GameManager not found after 5 seconds");
    }

    private void OnGameStateChanged(GameManager.GameState newState)
    {
        if (!hideInPlanetMode)
            return;

        Debug.Log($"[SpaceBackgroundManager] Game state changed to: {newState}");

        switch (newState)
        {
            case GameManager.GameState.SpaceExploration:
                ShowBackground();
                FindAndSetPlayer();
                break;

            case GameManager.GameState.PlanetExploration:
                HideBackground();
                break;

            case GameManager.GameState.Loading:
                break;

            default:
                HideBackground();
                break;
        }
    }

    public void ShowBackground()
    {
        if (backgroundQuad == null)
        {
            Debug.LogWarning("[SpaceBackgroundManager] Background quad was null, recreating...");
            CreateBackground();
            
            if (isInitialized)
            {
                InitializeBackgroundProperties();
            }
        }

        if (backgroundQuad != null && !isBackgroundVisible)
        {
            backgroundQuad.SetActive(true);
            isBackgroundVisible = true;
            Debug.Log("[SpaceBackgroundManager] Background shown");
        }
        else if (backgroundQuad != null && isBackgroundVisible)
        {
            Debug.Log("[SpaceBackgroundManager] Background already visible");
        }
    }

    public void HideBackground()
    {
        if (backgroundQuad != null && isBackgroundVisible)
        {
            backgroundQuad.SetActive(false);
            isBackgroundVisible = false;
            Debug.Log("[SpaceBackgroundManager] Background hidden");
        }
        else if (isBackgroundVisible)
        {
            Debug.Log("[SpaceBackgroundManager] Background already hidden");
        }
    }

    private void FindAndSetPlayer()
    {
        if (playerTransform == null)
        {
            var shipController = FindObjectOfType<ShipController>();
            if (shipController != null)
            {
                playerTransform = shipController.transform;
                lastPlayerPosition = playerTransform.position;
                Debug.Log("[SpaceBackgroundManager] Player found and set");
            }
        }
    }

    private async UniTaskVoid InitializeBackgroundAsync()
    {
        CreateBackground();

        await WaitForManagers();

        InitializeBackgroundProperties();

        await WaitForPlayer();

        isInitialized = true;
        Debug.Log("[SpaceBackgroundManager] Fully initialized");
    }

    private async UniTask WaitForManagers()
    {
        int maxAttempts = 50;
        int attempts = 0;

        while (attempts < maxAttempts)
        {
            if (UniverseManager.Instance != null)
            {
                Debug.Log($"[SpaceBackgroundManager] UniverseManager found after {attempts} attempts");
                return;
            }

            attempts++;
            await UniTask.Delay(100);
        }

        Debug.LogWarning("[SpaceBackgroundManager] UniverseManager not found after 5 seconds, using default seed");
    }

    private async UniTask WaitForPlayer()
    {
        int maxAttempts = 50;
        int attempts = 0;

        while (attempts < maxAttempts)
        {
            var shipController = FindObjectOfType<ShipController>();
            if (shipController != null)
            {
                playerTransform = shipController.transform;
                lastPlayerPosition = playerTransform.position;
                Debug.Log($"[SpaceBackgroundManager] ShipController found after {attempts} attempts");
                return;
            }

            attempts++;
            await UniTask.Delay(100);
        }

        Debug.LogWarning("[SpaceBackgroundManager] ShipController not found after 5 seconds, parallax will be disabled");
        enableParallax = false;
    }

    private void CreateBackground()
    {
        if (backgroundQuad != null)
        {
            Destroy(backgroundQuad);
            backgroundQuad = null;
        }

        backgroundQuad = GameObject.CreatePrimitive(PrimitiveType.Quad);
        backgroundQuad.name = "SpaceBackground";
        backgroundQuad.transform.SetParent(transform);

        backgroundQuad.transform.localPosition = new Vector3(0f, 0f, backgroundZ);
        backgroundQuad.transform.localScale = new Vector3(backgroundSize.x, backgroundSize.y, 1f);
        backgroundQuad.transform.rotation = Quaternion.identity;

        Destroy(backgroundQuad.GetComponent<Collider>());

        backgroundQuad.layer = LayerMask.NameToLayer("Default");
        if (backgroundQuad.layer == -1)
        {
            backgroundQuad.layer = 0;
        }

        if (backgroundMaterial != null)
        {
            runtimeMaterial = new Material(backgroundMaterial);

            var renderer = backgroundQuad.GetComponent<MeshRenderer>();
            renderer.material = runtimeMaterial;

            Debug.Log($"[SpaceBackgroundManager] Background quad created at Z={backgroundZ}");
            Debug.Log($"[SpaceBackgroundManager] Shader: {runtimeMaterial.shader.name}");
            Debug.Log($"[SpaceBackgroundManager] RenderQueue: {runtimeMaterial.renderQueue}");
        }
        else
        {
            Debug.LogError("[SpaceBackgroundManager] No background material assigned!");
        }
    }

    private void InitializeBackgroundProperties()
    {
        if (runtimeMaterial == null)
        {
            Debug.LogError("[SpaceBackgroundManager] Runtime material is null!");
            return;
        }

        if (UniverseManager.Instance != null)
        {
            float seed = UniverseManager.Instance.SeedHash;
            runtimeMaterial.SetFloat("_Seed", seed);
            Debug.Log($"[SpaceBackgroundManager] Background initialized with seed: {seed}");
        }
        else
        {
            runtimeMaterial.SetFloat("_Seed", Random.Range(0f, 10000f));
            Debug.LogWarning("[SpaceBackgroundManager] Using default random seed for background");
        }

        runtimeMaterial.SetColor("_DeepSpaceColor", deepSpaceColor);
        runtimeMaterial.SetColor("_NebulaColor1", nebulaColor1);
        runtimeMaterial.SetColor("_NebulaColor2", nebulaColor2);

        runtimeMaterial.SetFloat("_StarDensity", starDensity);
        runtimeMaterial.SetFloat("_StarBrightness", starBrightness);
        runtimeMaterial.SetFloat("_NebulaIntensity", nebulaIntensity);
        runtimeMaterial.SetFloat("_NebulaTurbulence", nebulaTurbulence);
        runtimeMaterial.SetFloat("_ParallaxStrength", parallaxStrength);

        Debug.Log("[SpaceBackgroundManager] Background properties initialized");
    }

    private void UpdateParallax()
    {
        if (playerTransform == null) return;

        Vector2 currentPosition = playerTransform.position;
        Vector2 deltaPosition = currentPosition - lastPlayerPosition;

        Vector2 parallaxOffset = -deltaPosition * parallaxStrength * 0.01f;

        if (runtimeMaterial != null && runtimeMaterial.HasProperty("_ParallaxOffset"))
        {
            Vector2 currentOffset = runtimeMaterial.GetVector("_ParallaxOffset");
            currentOffset += parallaxOffset;
            runtimeMaterial.SetVector("_ParallaxOffset", currentOffset);
        }

        lastPlayerPosition = currentPosition;

        if (backgroundQuad != null)
        {
            backgroundQuad.transform.position = new Vector3(
                currentPosition.x,
                currentPosition.y,
                backgroundZ
            );
        }
    }

    public void SetStarDensity(float density)
    {
        starDensity = density;
        if (runtimeMaterial != null)
            runtimeMaterial.SetFloat("_StarDensity", density);
    }

    public void SetNebulaIntensity(float intensity)
    {
        nebulaIntensity = intensity;
        if (runtimeMaterial != null)
            runtimeMaterial.SetFloat("_NebulaIntensity", intensity);
    }

    public void SetNebulaColors(Color color1, Color color2)
    {
        nebulaColor1 = color1;
        nebulaColor2 = color2;
        if (runtimeMaterial != null)
        {
            runtimeMaterial.SetColor("_NebulaColor1", color1);
            runtimeMaterial.SetColor("_NebulaColor2", color2);
        }
    }

    public void SetVariantBasedOnPosition(Vector2 position)
    {
        if (runtimeMaterial == null) return;

        float x = position.x * 0.001f;
        float y = position.y * 0.001f;

        Color nebula1 = new Color(
            0.3f + Mathf.Sin(x) * 0.2f,
            0.1f + Mathf.Cos(y) * 0.1f,
            0.5f + Mathf.Sin(x + y) * 0.2f,
            1f
        );

        Color nebula2 = new Color(
            0.1f + Mathf.Cos(x) * 0.1f,
            0.3f + Mathf.Sin(y) * 0.2f,
            0.6f + Mathf.Cos(x - y) * 0.2f,
            1f
        );

        runtimeMaterial.SetColor("_NebulaColor1", nebula1);
        runtimeMaterial.SetColor("_NebulaColor2", nebula2);
    }

    public void SetPlayerTransform(Transform player)
    {
        if (player != null)
        {
            playerTransform = player;
            lastPlayerPosition = player.position;
            Debug.Log("[SpaceBackgroundManager] Player transform manually set");
        }
    }

    private void OnDestroy()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnGameStateChanged -= OnGameStateChanged;
        }

        if (runtimeMaterial != null)
        {
            Destroy(runtimeMaterial);
        }

        if (backgroundQuad != null)
        {
            Destroy(backgroundQuad);
        }

        if (Instance == this)
        {
            Instance = null;
        }
    }
    
    [ContextMenu("Refresh Visibility State")]
    public void RefreshVisibilityState()
    {
        if (GameManager.Instance != null)
        {
            OnGameStateChanged(GameManager.Instance.CurrentState);
        }
    }
    
    [ContextMenu("Recreate Background")]
    public void RecreateBackground()
    {
        Debug.Log("[SpaceBackgroundManager] Forcing background recreation...");
        CreateBackground();
        if (isInitialized)
        {
            InitializeBackgroundProperties();
        }
        ShowBackground();
    }
}