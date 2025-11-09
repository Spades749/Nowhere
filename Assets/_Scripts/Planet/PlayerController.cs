using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    #region Components
    private Rigidbody2D rb;
    private PlayerInput playerInput;

    private InputAction moveAction;
    private InputAction jumpAction;
    private InputAction interactAction;
    private InputAction mineAction;
    #endregion

    #region Movement Settings
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 8f;
    [SerializeField] private float acceleration = 50f;
    [SerializeField] private float deceleration = 50f;
    [SerializeField] private float airControl = 0.5f;

    private float moveInput;
    private float currentVelocityX;
    #endregion

    #region Jump Settings
    [Header("Jump")]
    [SerializeField] private float jumpForce = 15f;
    [SerializeField] private float fallMultiplier = 2.5f;
    [SerializeField] private float lowJumpMultiplier = 2f;
    [SerializeField] private int maxJumps = 1;

    private int jumpsRemaining;
    private bool isJumpPressed;
    #endregion

    #region Ground Check
    [Header("Ground Check")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private Vector2 groundCheckSize = new Vector2(0.8f, 0.1f);
    [SerializeField] private LayerMask groundLayer;

    private bool isGrounded;
    private bool wasGrounded;
    #endregion

    #region Mining & Interaction
    [Header("Mining")]
    [SerializeField] private float miningRange = 2f;
    [SerializeField] private float miningCooldown = 0.5f;
    [SerializeField] private LayerMask tileLayer;

    private float lastMineTime;
    #endregion

    #region Sprite
    [Header("Visuals")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private bool flipSpriteOnDirection = true;
    #endregion

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        playerInput = GetComponent<PlayerInput>();

        if (playerInput == null)
        {
            playerInput = gameObject.AddComponent<PlayerInput>();
        }

        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }

        SetupInputActions();
    }

    private void OnEnable()
    {
        if (moveAction != null) moveAction.Enable();
        if (jumpAction != null) jumpAction.Enable();
        if (interactAction != null) interactAction.Enable();
        if (mineAction != null) mineAction.Enable();
    }

    private void OnDisable()
    {
        if (moveAction != null) moveAction.Disable();
        if (jumpAction != null) jumpAction.Disable();
        if (interactAction != null) interactAction.Disable();
        if (mineAction != null) mineAction.Disable();
    }

    private void SetupInputActions()
    {
        if (playerInput.actions == null)
        {
            Debug.LogError("PlayerInput actions asset is not assigned!");
            return;
        }

        moveAction = playerInput.actions["Move"];
        jumpAction = playerInput.actions["Jump"];
        interactAction = playerInput.actions["Interact"];
        mineAction = playerInput.actions["Mine"];

        if (jumpAction != null)
        {
            jumpAction.performed += OnJumpPerformed;
            jumpAction.canceled += OnJumpCanceled;
        }

        if (interactAction != null)
        {
            interactAction.performed += OnInteractPerformed;
        }

        if (mineAction != null)
        {
            mineAction.performed += OnMinePerformed;
        }
    }

    private void Update()
    {
        if (GameManager.Instance.CurrentState != GameManager.GameState.PlanetExploration)
            return;

        // Read input
        if (moveAction != null)
        {
            moveInput = moveAction.ReadValue<Vector2>().x;
        }

        // Check ground
        CheckGround();

        // Handle sprite flip
        HandleSpriteFlip();
    }

    private void FixedUpdate()
    {
        if (GameManager.Instance.CurrentState != GameManager.GameState.PlanetExploration)
            return;

        HandleMovement();
        HandleGravity();
    }

    private void HandleMovement()
    {
        float targetVelocityX = moveInput * moveSpeed;
        float accel = isGrounded ? acceleration : acceleration * airControl;

        currentVelocityX = Mathf.MoveTowards(
            rb.linearVelocity.x,
            targetVelocityX,
            accel * Time.fixedDeltaTime
        );

        rb.linearVelocity = new Vector2(currentVelocityX, rb.linearVelocity.y);
    }

    private void HandleGravity()
    {
        // Better jump physics (feel)
        if (rb.linearVelocity.y < 0)
        {
            // Falling faster
            rb.linearVelocity += Vector2.up * Physics2D.gravity.y * (fallMultiplier - 1) * Time.fixedDeltaTime;
        }
        else if (rb.linearVelocity.y > 0 && !isJumpPressed)
        {
            // Short jump when releasing button
            rb.linearVelocity += Vector2.up * Physics2D.gravity.y * (lowJumpMultiplier - 1) * Time.fixedDeltaTime;
        }
    }

    private void CheckGround()
    {
        wasGrounded = isGrounded;

        if (groundCheck != null)
        {
            isGrounded = Physics2D.OverlapBox(
                groundCheck.position,
                groundCheckSize,
                0f,
                groundLayer
            );
        }
        else
        {
            isGrounded = Physics2D.OverlapCircle(
                transform.position + Vector3.down * 0.5f,
                0.5f,
                groundLayer
            );
        }

        // Reset jumps when landing
        if (isGrounded && !wasGrounded)
        {
            jumpsRemaining = maxJumps;
        }
    }

    private void HandleSpriteFlip()
    {
        if (!flipSpriteOnDirection || spriteRenderer == null)
            return;

        if (moveInput > 0.1f)
        {
            spriteRenderer.flipX = false;
        }
        else if (moveInput < -0.1f)
        {
            spriteRenderer.flipX = true;
        }
    }

    #region Input Callbacks
    private void OnJumpPerformed(InputAction.CallbackContext context)
    {
        if (jumpsRemaining > 0)
        {
            Jump();
        }
    }

    private void OnJumpCanceled(InputAction.CallbackContext context)
    {
        isJumpPressed = false;
    }

    private void Jump()
    {
        isJumpPressed = true;
        jumpsRemaining--;

        // Reset vertical velocity for consistent jump height
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
        rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);

        Debug.Log($"Jump! (Remaining: {jumpsRemaining})");
    }

    private void OnInteractPerformed(InputAction.CallbackContext context)
    {
        // TODO: Implement interaction with objects (chests, NPCs, etc.)
        Debug.Log("Interact!");
    }

    private void OnMinePerformed(InputAction.CallbackContext context)
    {
        if (Time.time - lastMineTime < miningCooldown)
            return;

        MineTile();
        lastMineTime = Time.time;
    }
    #endregion

    #region Mining
    private void MineTile()
    {
        // Raycast pour trouver le tile le plus proche
        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector2 direction = (mousePos - (Vector2)transform.position).normalized;

        RaycastHit2D hit = Physics2D.Raycast(
            transform.position,
            direction,
            miningRange,
            tileLayer
        );

        if (hit.collider != null)
        {
            Debug.Log($"Mining tile at {hit.point}");

            // TODO: Détruire le tile et ajouter ressource à l'inventaire
            // PlanetChunkManager.Instance.DestroyTileAt(hit.point);
            // InventorySystem.Instance.AddResource(resourceType, 1);
        }
    }
    #endregion

    #region Public API
    public void SetPosition(Vector2 position)
    {
        transform.position = position;
    }

    public Vector2 GetPosition()
    {
        return transform.position;
    }

    public bool IsGrounded()
    {
        return isGrounded;
    }
    #endregion

    #region Gizmos
    private void OnDrawGizmosSelected()
    {
        // Draw ground check
        if (groundCheck != null)
        {
            Gizmos.color = isGrounded ? Color.green : Color.red;
            Gizmos.DrawWireCube(groundCheck.position, groundCheckSize);
        }

        // Draw mining range
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, miningRange);
    }
    #endregion
}