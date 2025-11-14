using UnityEngine;
using UnityEngine.InputSystem;

public class PlanetTestGenerator : MonoBehaviour
{
    [Header("Test Configuration")]
    [SerializeField] private bool enableTestMode = true;
    [SerializeField] private PlanetSize testPlanetSize = PlanetSize.Medium;

    [Header("Input System (Unity 6)")]
    [SerializeField] private InputActionAsset inputActions;
    [SerializeField] private string actionMapName = "Planet";

    private InputAction aquaticTestAction;
    private InputAction desertTestAction;
    private InputAction rockyTestAction;
    private InputAction forestTestAction;

    private void OnEnable()
    {
        if (!enableTestMode) return;

        if (inputActions == null)
        {
            Debug.Log("[PlanetTestGenerator] No InputActionAsset assigned, using keyboard shortcuts");
            SetupKeyboardShortcuts();
        }
        else
        {
            SetupInputActions();
        }
    }

    private void OnDisable()
    {
        if (!enableTestMode) return;

        CleanupActions();
    }

    private void CleanupActions()
    {
        if (inputActions == null)
        {
            aquaticTestAction?.Disable();
            desertTestAction?.Disable();
            rockyTestAction?.Disable();
            forestTestAction?.Disable();

            aquaticTestAction?.Dispose();
            desertTestAction?.Dispose();
            rockyTestAction?.Dispose();
            forestTestAction?.Dispose();
        }
        else
        {
            if (aquaticTestAction != null) aquaticTestAction.performed -= OnAquaticTest;
            if (desertTestAction != null) desertTestAction.performed -= OnDesertTest;
            if (rockyTestAction != null) rockyTestAction.performed -= OnRockyTest;
            if (forestTestAction != null) forestTestAction.performed -= OnForestTest;
        }
    }

    private void SetupKeyboardShortcuts()
    {
        aquaticTestAction = new InputAction("AquaticTest", binding: "<Keyboard>/1");
        desertTestAction = new InputAction("DesertTest", binding: "<Keyboard>/2");
        rockyTestAction = new InputAction("RockyTest", binding: "<Keyboard>/3");
        forestTestAction = new InputAction("ForestTest", binding: "<Keyboard>/4");

        aquaticTestAction.performed += OnAquaticTest;
        desertTestAction.performed += OnDesertTest;
        rockyTestAction.performed += OnRockyTest;
        forestTestAction.performed += OnForestTest;

        aquaticTestAction.Enable();
        desertTestAction.Enable();
        rockyTestAction.Enable();
        forestTestAction.Enable();

        Debug.Log("[PlanetTestGenerator] Test mode enabled! Press 1/2/3/4 to generate planets");
    }

    private void SetupInputActions()
    {
        var actionMap = inputActions.FindActionMap(actionMapName);
        if (actionMap == null)
        {
            Debug.LogWarning($"[PlanetTestGenerator] ActionMap '{actionMapName}' not found in InputActionAsset!");
            Debug.Log("[PlanetTestGenerator] Falling back to keyboard shortcuts (1/2/3/4)");
            SetupKeyboardShortcuts();
            return;
        }
        
        aquaticTestAction = actionMap.FindAction("Aquatic");
        desertTestAction = actionMap.FindAction("Desert");
        rockyTestAction = actionMap.FindAction("Rocky");
        forestTestAction = actionMap.FindAction("Forest");
        
        if (aquaticTestAction == null || desertTestAction == null || 
            rockyTestAction == null || forestTestAction == null)
        {
            Debug.LogWarning($"[PlanetTestGenerator] One or more test actions not found in ActionMap '{actionMapName}'!");
            Debug.Log("[PlanetTestGenerator] Expected actions: Aquatic, Desert, Rocky, Forest");
            Debug.Log("[PlanetTestGenerator] Falling back to keyboard shortcuts (1/2/3/4)");
            SetupKeyboardShortcuts();
            return;
        }
        
        aquaticTestAction.performed += OnAquaticTest;
        desertTestAction.performed += OnDesertTest;
        rockyTestAction.performed += OnRockyTest;
        forestTestAction.performed += OnForestTest;
        
        actionMap.Enable();
        
        Debug.Log($"[PlanetTestGenerator] Test mode enabled with ActionMap '{actionMapName}'! Press 1/2/3/4 to generate planets");
    }

    private void OnAquaticTest(InputAction.CallbackContext context)
    {
        Debug.Log("[TEST] Generating Aquatic Planet...");
        GenerateTestPlanet(PlanetType.Aquatic);
    }

    private void OnDesertTest(InputAction.CallbackContext context)
    {
        Debug.Log("[TEST] Generating Desert Planet...");
        GenerateTestPlanet(PlanetType.Desert);
    }

    private void OnRockyTest(InputAction.CallbackContext context)
    {
        Debug.Log("[TEST] Generating Rocky Planet...");
        GenerateTestPlanet(PlanetType.Rocky);
    }

    private void OnForestTest(InputAction.CallbackContext context)
    {
        Debug.Log("[TEST] Generating Forest Planet...");
        GenerateTestPlanet(PlanetType.Forest);
    }

    private void GenerateTestPlanet(PlanetType planetType)
    {
        if (!enableTestMode)
        {
            Debug.LogWarning("[TEST] Test mode is disabled!");
            return;
        }

        PlanetData testPlanet = new PlanetData
        {
            planetType = planetType,
            planetName = $"Test-{planetType}-{Random.Range(100, 999)}",
            size = testPlanetSize,
            planetSeed = Random.Range(0, 999999),
            worldPosition = Vector2.zero,
            chunkCoordinate = Vector2Int.zero
        };

        Debug.Log($"[TEST] Created test planet: {testPlanet.planetName} ({testPlanet.planetType})");

        if (GameManager.Instance != null)
        {
            GameManager.Instance.EnterPlanet(testPlanet);
        }
        else
        {
            Debug.LogError("[TEST] GameManager not found! Cannot load planet scene.");
        }
    }
    
    [ContextMenu("Test Generate Aquatic Planet")]
    public void TestAquatic()
    {
        GenerateTestPlanet(PlanetType.Aquatic);
    }

    [ContextMenu("Test Generate Desert Planet")]
    public void TestDesert()
    {
        GenerateTestPlanet(PlanetType.Desert);
    }

    [ContextMenu("Test Generate Rocky Planet")]
    public void TestRocky()
    {
        GenerateTestPlanet(PlanetType.Rocky);
    }

    [ContextMenu("Test Generate Forest Planet")]
    public void TestForest()
    {
        GenerateTestPlanet(PlanetType.Forest);
    }

    /*
    #region Update avec Input.GetKeyDown (fallback si Input System ne marche pas)
    private void Update()
    {
        if (!enableTestMode) return;

        if (Input.GetKeyDown(KeyCode.Alpha1) || Input.GetKeyDown(KeyCode.Keypad1))
        {
            GenerateTestPlanet(PlanetType.Aquatic);
        }
        else if (Input.GetKeyDown(KeyCode.Alpha2) || Input.GetKeyDown(KeyCode.Keypad2))
        {
            GenerateTestPlanet(PlanetType.Desert);
        }
        else if (Input.GetKeyDown(KeyCode.Alpha3) || Input.GetKeyDown(KeyCode.Keypad3))
        {
            GenerateTestPlanet(PlanetType.Rocky);
        }
        else if (Input.GetKeyDown(KeyCode.Alpha4) || Input.GetKeyDown(KeyCode.Keypad4))
        {
            GenerateTestPlanet(PlanetType.Forest);
        }
    }
    #endregion
    */
}