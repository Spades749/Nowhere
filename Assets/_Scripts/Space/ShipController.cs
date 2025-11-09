using UnityEngine;
using UnityEngine.InputSystem;
using Cysharp.Threading.Tasks;

[RequireComponent(typeof(Rigidbody2D))]
public class ShipController : MonoBehaviour
{
    #region Components
    private Rigidbody2D rb;
    private ShipStats shipStats;
    private PlayerInput playerInput;

    private InputAction moveAction;
    private InputAction interactAction;
    #endregion

    #region Movement Settings
    [Header("Movement")]
    [SerializeField] private float acceleration = 10f;
    [SerializeField] private float deceleration = 5f;
    [SerializeField] private float maxSpeed = 10f;
    [SerializeField] private float rotationSpeed = 180f;
    [SerializeField] private bool useRotation = true;

    private Vector2 moveInput;
    private Vector2 currentVelocity;
    #endregion

    #region Planet Interaction
    [Header("Planet Interaction")]
    [SerializeField] private float interactionRange = 5f;
    [SerializeField] private LayerMask planetLayer;

    private PlanetData nearestPlanet;
    private bool canInteract = false;
    #endregion

    #region Camera
    [Header("Camera Reference")]
    [SerializeField] private Transform cameraTarget;
    #endregion

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        shipStats = ShipStats.Instance;
        playerInput = GetComponent<PlayerInput>();

        if (playerInput == null)
        {
            playerInput = gameObject.AddComponent<PlayerInput>();
        }

        SetupInputActions();
    }

    private void Start()
    {
        if (shipStats != null)
        {
            maxSpeed = shipStats.CurrentSpeed;
        }
    }

    private void OnEnable()
    {
        if (moveAction != null) moveAction.Enable();
        if (interactAction != null) interactAction.Enable();
    }

    private void OnDisable()
    {
        if (moveAction != null) moveAction.Disable();
        if (interactAction != null) interactAction.Disable();
    }

    private void SetupInputActions()
    {
        if (playerInput.actions == null)
        {
            Debug.LogError("PlayerInput actions asset is not assigned!");
            return;
        }

        moveAction = playerInput.actions["Move"];
        interactAction = playerInput.actions["Interact"];

        if (interactAction != null)
        {
            interactAction.performed += OnInteractPerformed;
        }
    }

    private void Update()
    {
        if (GameManager.Instance.CurrentState != GameManager.GameState.SpaceExploration)
            return;

        // Read input
        if (moveAction != null)
        {
            moveInput = moveAction.ReadValue<Vector2>();
        }

        // Check for nearby planets
        CheckNearbyPlanets();
    }

    private void FixedUpdate()
    {
        if (GameManager.Instance.CurrentState != GameManager.GameState.SpaceExploration)
            return;

        HandleMovement();
        HandleRotation();
    }

    private void HandleMovement()
    {
        // Calculate target velocity
        Vector2 targetVelocity = moveInput * maxSpeed;

        // Smooth acceleration/deceleration
        if (moveInput.magnitude > 0.1f)
        {
            currentVelocity = Vector2.MoveTowards(
                currentVelocity,
                targetVelocity,
                acceleration * Time.fixedDeltaTime
            );
        }
        else
        {
            currentVelocity = Vector2.MoveTowards(
                currentVelocity,
                Vector2.zero,
                deceleration * Time.fixedDeltaTime
            );
        }

        rb.linearVelocity = currentVelocity;
    }

    private void HandleRotation()
    {
        if (!useRotation || moveInput.magnitude < 0.1f)
            return;

        // Calculate target angle
        float targetAngle = Mathf.Atan2(moveInput.y, moveInput.x) * Mathf.Rad2Deg - 90f;

        // Smooth rotation
        float currentAngle = rb.rotation;
        float newAngle = Mathf.MoveTowardsAngle(
            currentAngle,
            targetAngle,
            rotationSpeed * Time.fixedDeltaTime
        );

        rb.MoveRotation(newAngle);
    }

    private void CheckNearbyPlanets()
    {
        if (UniverseManager.Instance == null)
            return;

        // Get planets in scan range
        var nearbyPlanets = UniverseManager.Instance.GetPlanetsInRadius(
            transform.position,
            shipStats != null ? shipStats.CurrentScanRange : 100f
        );

        // Find nearest planet in interaction range
        nearestPlanet = null;
        float nearestDistance = interactionRange;

        foreach (var planet in nearbyPlanets)
        {
            float distance = Vector2.Distance(transform.position, planet.worldPosition);
            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearestPlanet = planet;
            }
        }

        canInteract = nearestPlanet != null;
    }

    private void OnInteractPerformed(InputAction.CallbackContext context)
    {
        if (canInteract && nearestPlanet != null)
        {
            InteractWithPlanet(nearestPlanet).Forget();
        }
    }

    private async UniTaskVoid InteractWithPlanet(PlanetData planet)
    {
        Debug.Log($"Interacting with planet: {planet.planetName}");

        // Notify GameManager
        GameManager.Instance.EnterPlanet(planet);

        // Transition to planet scene
        await TransitionToPlanet(planet);
    }

    private async UniTask TransitionToPlanet(PlanetData planet)
    {
        // TODO: Add transition animation (zoom vers la planète)

        // Load planet scene
        if (SceneManager.instance != null)
        {
            SceneManager.instance.CallSceneLoad("PlanetExploration", UnityEngine.SceneManagement.LoadSceneMode.Additive);

            // Wait for scene to load
            await UniTask.Delay(100);

            // Unload space scene
            SceneManager.instance.CallSceneUnload("SpaceExploration");

            // Update game state
            GameManager.Instance.SetGameState(GameManager.GameState.PlanetExploration);

            // Mark planet as visited
            if (PlayerPreferences.Instance != null)
            {
                PlayerPreferences.Instance.IncrementPlanetsVisited();
            }
        }
    }

    #region Public API
    public void SetPosition(Vector2 position)
    {
        transform.position = position;
    }

    public Vector2 GetPosition()
    {
        return transform.position;
    }

    public bool CanInteractWithPlanet()
    {
        return canInteract;
    }

    public PlanetData GetNearestPlanet()
    {
        return nearestPlanet;
    }
    #endregion

    #region Gizmos
    private void OnDrawGizmosSelected()
    {
        // Draw interaction range
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, interactionRange);

        // Draw scan range
        if (shipStats != null)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(transform.position, shipStats.CurrentScanRange);
        }

        // Draw line to nearest planet
        if (nearestPlanet != null)
        {
            Gizmos.color = canInteract ? Color.green : Color.red;
            Gizmos.DrawLine(transform.position, nearestPlanet.worldPosition);
        }
    }
    #endregion
}