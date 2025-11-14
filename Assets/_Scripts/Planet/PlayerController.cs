using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Animator))]
public class PlayerController : MonoBehaviour
{
    #region Components
    private Rigidbody2D rb;
    private PlayerInput playerInput;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    #endregion

    #region Movement Settings
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 8f;
    [SerializeField] private float acceleration = 50f;
    #endregion

    #region Jump Settings
    [Header("Jump")]
    [SerializeField] private float jumpForce = 15f;
    [SerializeField] private int maxJumps = 1;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.2f;
    [SerializeField] private LayerMask groundLayer;
    #endregion

    #region Input State
    private Vector2 moveInput;
    private bool jumpPressed;
    #endregion

    #region Jump State
    private int jumpsRemaining;
    private bool isGrounded;
    #endregion

    #region Animation State
    private float currentMoveSpeed;
    private bool facingRight = true;
    #endregion

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        playerInput = GetComponent<PlayerInput>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (rb == null)
        {
            Debug.LogError("Rigidbody2D not found on PlayerController!");
        }

        if (playerInput == null)
        {
            Debug.LogError("PlayerInput not found on PlayerController!");
        }

        if (animator == null)
        {
            Debug.LogWarning("Animator not found! Animations will not work.");
        }

        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }

        if (groundCheck == null)
        {
            Debug.LogWarning("GroundCheck not assigned! Creating default...");
            GameObject groundCheckObj = new GameObject("GroundCheck");
            groundCheckObj.transform.SetParent(transform);
            groundCheckObj.transform.localPosition = new Vector3(0, -0.5f, 0);
            groundCheck = groundCheckObj.transform;
        }

        jumpsRemaining = maxJumps;
    }

    private void Start()
    {
        if (CameraManager.Instance != null)
        {
            CameraManager.Instance.SetPlanetTarget(transform);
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
                actions["Jump"].performed += OnJump;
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
                actions["Jump"].performed -= OnJump;
            }
        }
    }

    private void Update()
    {
        if (playerInput == null || rb == null)
        {
            return;
        }


    }

    private void FixedUpdate()
    {
        if (playerInput == null || rb == null)
        {
            return;
        }
        
        UpdateGroundCheck();
        HandleJump();
        HandleFlip();
        UpdateAnimations();
        HandleMovement();
    }

    #region Input Callbacks
    private void OnMove(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }

    private void OnJump(InputAction.CallbackContext context)
    {
        jumpPressed = true;
    }
    #endregion

    #region Movement
    private void HandleMovement()
    {
        float targetVelocityX = moveInput.x * moveSpeed;
        float velocityX = Mathf.Lerp(rb.linearVelocity.x, targetVelocityX, acceleration * Time.fixedDeltaTime);
        rb.linearVelocity = new Vector2(velocityX, rb.linearVelocity.y);

        currentMoveSpeed = Mathf.Abs(rb.linearVelocity.x);
    }
    #endregion

    #region Jump
    private void UpdateGroundCheck()
    {
        if (groundCheck == null)
            return;

        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        if (isGrounded)
        {
            jumpsRemaining = maxJumps;
        }
    }

    private void HandleJump()
    {
        if (jumpPressed && jumpsRemaining > 0)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            jumpsRemaining--;
            jumpPressed = false;
        }

        jumpPressed = false;
    }
    #endregion

    #region Animations
    private void UpdateAnimations()
    {
        if (animator == null)
            return;

        animator.SetFloat("MoveSpeed", currentMoveSpeed);
        animator.SetFloat("VelocityY", rb.linearVelocity.y);
        animator.SetBool("IsGrounded", isGrounded);
    }

    private void HandleFlip()
    {
        if (moveInput.x > 0 && !facingRight)
        {
            Flip();
        }
        else if (moveInput.x < 0 && facingRight)
        {
            Flip();
        }
    }

    private void Flip()
    {
        facingRight = !facingRight;

        if (spriteRenderer != null)
        {
            spriteRenderer.flipX = !facingRight;
        }
        else
        {
            Vector3 scale = transform.localScale;
            scale.x *= -1;
            transform.localScale = scale;
        }
    }
    #endregion

    #region Gizmos
    private void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = isGrounded ? Color.green : Color.red;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }
    }
    #endregion
}