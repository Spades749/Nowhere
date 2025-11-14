using UnityEngine;
using UnityEngine.InputSystem;
using Cysharp.Threading.Tasks;

public class RocketSpawnPoint : MonoBehaviour
{
    public static RocketSpawnPoint Instance { get; private set; }
    
    #region Configuration
    [Header("Rocket Settings")]
    [SerializeField] private GameObject rocketPrefab;
    [SerializeField] private Sprite rocketSprite;
    [SerializeField] private Vector2 rocketOffset = new Vector2(0, 1f);
    [SerializeField] private float interactionRange = 2f;
    
    [Header("Input (Unity Input System)")]
    [SerializeField] private InputActionReference callRocketAction;
    
    [Header("Visual Feedback")]
    [SerializeField] private KeyCode defaultKey = KeyCode.R;
    [SerializeField] private string callPromptText = "Press R to call rocket";
    [SerializeField] private string boardPromptText = "Press R to board rocket";
    #endregion
    
    #region State
    private GameObject spawnedRocket;
    private bool isRocketSpawned = false;
    private bool canInteract = true;
    private Transform playerTransform;
    #endregion
    
    #region Components
    private PlayerInput playerInput;
    #endregion
    
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    private void Start()
    {
        // Find player
        var player = FindObjectOfType<PlayerController>();
        if (player != null)
        {
            playerTransform = player.transform;
            playerInput = player.GetComponent<PlayerInput>();
        }
        
        // Setup input
        if (callRocketAction != null && callRocketAction.action != null)
        {
            callRocketAction.action.performed += OnRocketActionPerformed;
            callRocketAction.action.Enable();
        }
        
        Debug.Log("RocketSpawnPoint initialized");
    }
    
    private void OnDestroy()
    {
        if (callRocketAction != null && callRocketAction.action != null)
        {
            callRocketAction.action.performed -= OnRocketActionPerformed;
        }
        
        if (spawnedRocket != null)
        {
            Destroy(spawnedRocket);
        }
    }
    
    private void Update()
    {
        // Fallback si InputActionReference n'est pas configuré
        if (callRocketAction == null || callRocketAction.action == null)
        {
            if (Input.GetKeyDown(defaultKey) && canInteract)
            {
                HandleRocketAction();
            }
        }
    }
    
    private void OnRocketActionPerformed(InputAction.CallbackContext context)
    {
        if (canInteract)
        {
            HandleRocketAction();
        }
    }
    
    private void HandleRocketAction()
    {
        if (!isRocketSpawned)
        {
            // Call rocket
            SpawnRocket();
        }
        else
        {
            // Check if player is near rocket
            if (IsPlayerNearRocket())
            {
                BoardRocket();
            }
        }
    }
    
    private void SpawnRocket()
    {
        if (playerTransform == null)
        {
            Debug.LogWarning("Player not found!");
            return;
        }
        
        // Calculate spawn position near player
        Vector2 spawnPosition = (Vector2)playerTransform.position + rocketOffset;
        
        // Check if there's ground below
        Vector2 groundCheckPos = FindGroundBelow(spawnPosition);
        if (groundCheckPos != Vector2.zero)
        {
            spawnPosition = groundCheckPos;
        }
        
        // Create rocket
        if (rocketPrefab != null)
        {
            spawnedRocket = Instantiate(rocketPrefab, spawnPosition, Quaternion.identity);
            spawnedRocket.name = "Rocket";
        }
        else
        {
            // Create simple rocket sprite if no prefab
            spawnedRocket = CreateSimpleRocket(spawnPosition);
        }
        
        isRocketSpawned = true;
        Debug.Log($"Rocket spawned at {spawnPosition}");
    }
    
    private GameObject CreateSimpleRocket(Vector2 position)
    {
        GameObject rocket = new GameObject("Rocket");
        rocket.transform.position = position;
        
        // Add sprite renderer
        SpriteRenderer sr = rocket.AddComponent<SpriteRenderer>();
        if (rocketSprite != null)
        {
            sr.sprite = rocketSprite;
        }
        sr.sortingOrder = 10;
        
        // Add collider for interaction detection
        BoxCollider2D collider = rocket.AddComponent<BoxCollider2D>();
        collider.isTrigger = true;
        collider.size = new Vector2(1.5f, 3f);
        
        // Add visual indicator
        rocket.tag = "Rocket";
        
        return rocket;
    }
    
    private Vector2 FindGroundBelow(Vector2 position)
    {
        // Raycast down to find ground
        RaycastHit2D hit = Physics2D.Raycast(position, Vector2.down, 10f, LayerMask.GetMask("Ground"));
        
        if (hit.collider != null)
        {
            return hit.point + Vector2.up * 0.5f; // Slight offset above ground
        }
        
        return position; // Return original if no ground found
    }
    
    private bool IsPlayerNearRocket()
    {
        if (playerTransform == null || spawnedRocket == null)
            return false;
        
        float distance = Vector2.Distance(playerTransform.position, spawnedRocket.transform.position);
        return distance <= interactionRange;
    }
    
    private void BoardRocket()
    {
        if (!canInteract)
            return;
        
        canInteract = false;
        Debug.Log("Boarding rocket...");
        
        // Start return to space sequence
        ReturnToSpace().Forget();
    }
    
    private async UniTaskVoid ReturnToSpace()
    {
        // Disable player input
        if (playerInput != null)
        {
            playerInput.enabled = false;
        }
        
        // Optional: Play animation or fade effect
        await UniTask.Delay(500);
        
        // Call GameManager to exit planet
        if (GameManager.Instance != null)
        {
            GameManager.Instance.ExitPlanet();
        }
        else
        {
            Debug.LogError("GameManager not found!");
            canInteract = true;
            if (playerInput != null)
            {
                playerInput.enabled = true;
            }
        }
    }
    
    public void DespawnRocket()
    {
        if (spawnedRocket != null)
        {
            Destroy(spawnedRocket);
            spawnedRocket = null;
        }
        
        isRocketSpawned = false;
        canInteract = true;
    }
    
    private void OnDrawGizmosSelected()
    {
        if (spawnedRocket != null)
        {
            // Draw interaction range
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(spawnedRocket.transform.position, interactionRange);
        }
        
        if (playerTransform != null)
        {
            // Draw spawn offset
            Gizmos.color = Color.yellow;
            Vector2 spawnPos = (Vector2)playerTransform.position + rocketOffset;
            Gizmos.DrawWireSphere(spawnPos, 0.5f);
        }
    }
    
    #region UI Helper (optional)
    private void OnGUI()
    {
        if (playerTransform == null)
            return;
        
        // Simple prompt display
        GUIStyle style = new GUIStyle(GUI.skin.label);
        style.fontSize = 20;
        style.normal.textColor = Color.white;
        style.alignment = TextAnchor.MiddleCenter;
        
        if (!isRocketSpawned)
        {
            GUI.Label(new Rect(Screen.width / 2 - 150, Screen.height - 100, 300, 30), callPromptText, style);
        }
        else if (IsPlayerNearRocket())
        {
            GUI.Label(new Rect(Screen.width / 2 - 150, Screen.height - 100, 300, 30), boardPromptText, style);
        }
    }
    #endregion
}
