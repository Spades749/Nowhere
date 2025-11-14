using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class ShipController : MonoBehaviour
{
    #region Components
    private Rigidbody2D rb;
    private PlayerInput playerInput;
    #endregion

    #region Movement Settings
    [Header("Movement")]
    [SerializeField] private float acceleration = 10f;
    [SerializeField] private float deceleration = 5f;
    [SerializeField] private float maxSpeed = 10f;
    [SerializeField] private float rotationSpeed = 180f;
    [SerializeField] private bool useRotation = true;
    #endregion

    #region Interaction Settings
    [Header("Interaction")]
    [SerializeField] private float interactionRange = 30f;
    [SerializeField] private LayerMask planetLayer;
    #endregion

    #region Input State
    private Vector2 moveInput;
    #endregion

    #region Nearby Planet State
    private PlanetData nearbyPlanet;
    private bool wasNearPlanet = false;
    #endregion

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        playerInput = GetComponent<PlayerInput>();

        if (rb == null)
        {
            Debug.LogError("Rigidbody2D not found on ShipController!");
        }

        if (playerInput == null)
        {
            Debug.LogError("PlayerInput not found on ShipController!");
        }

        // CRITIQUE : Forcer le LayerMask "Planet" si pas configuré
        if (planetLayer.value == 0)
        {
            int planetLayerIndex = LayerMask.NameToLayer("Planet");
            if (planetLayerIndex != -1)
            {
                planetLayer = 1 << planetLayerIndex;
                Debug.Log($"[ShipController] Forced planetLayer to 'Planet' (mask: {planetLayer.value})");
            }
            else
            {
                Debug.LogError("[ShipController] Layer 'Planet' not found! Create it in Project Settings > Tags and Layers");
            }
        }
        else
        {
            Debug.Log($"[ShipController] planetLayer already configured: {planetLayer.value}");
        }
    }

    private void OnEnable()
    {
        if (playerInput != null)
        {
            var actions = playerInput.actions;
            if (actions != null)
            {
                actions["Move"].performed += OnMove;
                actions["Move"].canceled += OnMove;
                actions["Interact"].performed += OnInteract;
            }
        }
    }

    private void OnDisable()
    {
        if (playerInput != null)
        {
            var actions = playerInput.actions;
            if (actions != null)
            {
                actions["Move"].performed -= OnMove;
                actions["Move"].canceled -= OnMove;
                actions["Interact"].performed -= OnInteract;
            }
        }

        HidePlanetUI();
    }

    private void Update()
    {
        if (playerInput == null || rb == null)
        {
            return;
        }

        HandleRotation();
        CheckForPlanetInteraction();
    }

    private void FixedUpdate()
    {
        if (playerInput == null || rb == null)
        {
            return;
        }

        HandleMovement();
    }

    #region Input Callbacks
    private void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }

    private void OnInteract(InputAction.CallbackContext context)
    {
        TryInteractWithPlanet();
    }
    #endregion

    #region Movement
    private void HandleMovement()
    {
        if (moveInput.magnitude > 0.1f)
        {
            Vector2 force = moveInput.normalized * acceleration;
            rb.AddForce(force, ForceMode2D.Force);

            if (rb.linearVelocity.magnitude > maxSpeed)
            {
                rb.linearVelocity = rb.linearVelocity.normalized * maxSpeed;
            }
        }
        else
        {
            rb.linearVelocity = Vector2.Lerp(rb.linearVelocity, Vector2.zero, deceleration * Time.fixedDeltaTime);
        }
    }

    private void HandleRotation()
    {
        if (!useRotation || moveInput.magnitude < 0.1f)
            return;

        float targetAngle = Mathf.Atan2(moveInput.y, moveInput.x) * Mathf.Rad2Deg - 90f;
        float currentAngle = transform.eulerAngles.z;
        float newAngle = Mathf.LerpAngle(currentAngle, targetAngle, rotationSpeed * Time.deltaTime / 180f);
        transform.rotation = Quaternion.Euler(0, 0, newAngle);
    }
    #endregion

    #region Planet Interaction
    private void CheckForPlanetInteraction()
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, interactionRange, planetLayer);

        PlanetData closestPlanet = null;
        float closestDistance = interactionRange;

        if (colliders.Length > 0)
        {
            foreach (Collider2D col in colliders)
            {
                PlanetObject planetObj = col.GetComponent<PlanetObject>();
                if (planetObj != null && planetObj.Data != null)
                {
                    float distance = Vector2.Distance(transform.position, col.transform.position);

                    if (distance < closestDistance)
                    {
                        closestDistance = distance;
                        closestPlanet = planetObj.Data;
                    }
                }
            }
        }

        if (closestPlanet != null && closestPlanet != nearbyPlanet)
        {
            nearbyPlanet = closestPlanet;
            wasNearPlanet = true;

            ShowPlanetUI(nearbyPlanet);

            if (GameManager.Instance != null)
            {
                GameManager.Instance.SetNearbyPlanet(nearbyPlanet);
            }

            Debug.Log($"Nearby planet: {nearbyPlanet.planetName} (distance: {closestDistance:F1})");
        }
        else if (closestPlanet == null && wasNearPlanet)
        {
            HidePlanetUI();

            if (GameManager.Instance != null)
            {
                GameManager.Instance.ClearNearbyPlanet();
            }

            nearbyPlanet = null;
            wasNearPlanet = false;

            Debug.Log("Left planet proximity");
        }
    }

    private void ShowPlanetUI(PlanetData planet)
    {
        if (PlanetInteractionUI.Instance != null)
        {
            PlanetInteractionUI.Instance.ShowPlanetInteraction(planet.planetName);
        }
    }

    private void HidePlanetUI()
    {
        if (PlanetInteractionUI.Instance != null)
        {
            PlanetInteractionUI.Instance.HidePlanetInteraction();
        }
    }

    private void TryInteractWithPlanet()
    {
        if (nearbyPlanet == null)
        {
            Debug.LogWarning("No planet nearby to interact with!");
            return;
        }

        Debug.Log($"Interacting with planet: {nearbyPlanet.planetName}");

        HidePlanetUI();

        if (GameManager.Instance != null)
        {
            GameManager.Instance.EnterPlanet(nearbyPlanet);
        }
        else
        {
            Debug.LogError("GameManager not found!");
        }
    }
    #endregion

    #region Gizmos
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = nearbyPlanet != null ? Color.green : Color.yellow;
        Gizmos.DrawWireSphere(transform.position, interactionRange);

        if (nearbyPlanet != null && Application.isPlaying)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawLine(transform.position, nearbyPlanet.worldPosition);
        }
    }
    #endregion

    #region Public Accessors
    public PlanetData NearbyPlanet => nearbyPlanet;
    public bool IsNearPlanet => nearbyPlanet != null;
    public float InteractionRange => interactionRange;
    #endregion
}