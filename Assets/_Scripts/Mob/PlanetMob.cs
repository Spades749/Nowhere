using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D), typeof(SpriteRenderer))]
public class PlanetMob : MonoBehaviour
{
    #region Components
    private Rigidbody2D rb;
    private BoxCollider2D boxCollider;
    private SpriteRenderer spriteRenderer;
    #endregion
    
    #region Configuration
    private MobConfig.PlanetMobData mobData;
    private MobConfig config;
    #endregion
    
    #region Movement
    private Vector2 startPosition;
    private float patrolDistance;
    private int moveDirection = 1;
    private float moveSpeed;
    
    [Header("Ground Detection")]
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float groundCheckDistance = 0.1f;
    [SerializeField] private float edgeCheckDistance = 0.5f;
    
    private float lastFlipTime;
    private const float flipCooldown = 0.5f; // Cooldown entre les flips
    #endregion
    
    #region Animation
    private float animationTimer;
    private int currentFrame;
    private bool isDying;
    private float deathTimer;
    private const float deathDuration = 0.5f;
    #endregion
    
    #region Health
    private int currentHealth;
    private bool isDead;
    #endregion
    
    public void Initialize(MobConfig.PlanetMobData data, MobConfig globalConfig)
    {
        mobData = data;
        config = globalConfig;
        
        currentHealth = mobData.health;
        moveSpeed = mobData.moveSpeed;
        patrolDistance = mobData.patrolDistance;
        startPosition = transform.position;
        
        // Random starting direction
        moveDirection = Random.value > 0.5f ? 1 : -1;
        
        Debug.Log($"Mob initialized: {mobData.mobName} at {transform.position}");
    }
    
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        boxCollider = GetComponent<BoxCollider2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        
        // Configure Rigidbody2D for Unity 6
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.gravityScale = 3f;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        
        // Configure Collider
        boxCollider.isTrigger = false;
        
        // IMPORTANT: S'assurer que le mob n'est PAS sur le layer Ground
        if (gameObject.layer == LayerMask.NameToLayer("Ground"))
        {
            Debug.LogWarning($"Mob {gameObject.name} is on Ground layer! Changing to Default layer.");
            gameObject.layer = LayerMask.NameToLayer("Default");
        }
    }
    
    private void Update()
    {
        if (isDying)
        {
            HandleDeathAnimation();
            return;
        }
        
        if (isDead)
            return;
        
        UpdateAnimation();
    }
    
    private void FixedUpdate()
    {
        if (isDying || isDead)
            return;
        
        HandleMovement();
        CheckPatrolBounds();
    }
    
    #region Movement Logic
    private void HandleMovement()
    {
        // VERSION SIMPLIFIEE - Désactiver temporairement les checks wall/edge
        // pour identifier le problème
        
        // Apply movement
        float targetVelocityX = moveDirection * moveSpeed;
        rb.linearVelocity = new Vector2(targetVelocityX, rb.linearVelocity.y);
        
        // Update sprite direction
        spriteRenderer.flipX = moveDirection < 0;
        
        // Debug
        Debug.DrawRay(transform.position, Vector2.right * moveDirection * 2f, Color.cyan);
    }
    
    private void CheckPatrolBounds()
    {
        bool canFlip = Time.time - lastFlipTime >= flipCooldown;
        if (!canFlip)
            return;
        
        float distanceFromStart = transform.position.x - startPosition.x;
        
        // Flip basé sur la distance uniquement
        if (distanceFromStart > patrolDistance)
        {
            moveDirection = -1;
            spriteRenderer.flipX = true;
            lastFlipTime = Time.time;
            Debug.Log($"[{gameObject.name}] Flip LEFT at distance: {distanceFromStart:F2}");
        }
        else if (distanceFromStart < -patrolDistance)
        {
            moveDirection = 1;
            spriteRenderer.flipX = false;
            lastFlipTime = Time.time;
            Debug.Log($"[{gameObject.name}] Flip RIGHT at distance: {distanceFromStart:F2}");
        }
    }
    
    private void Flip()
    {
        moveDirection *= -1;
        spriteRenderer.flipX = moveDirection < 0;
        lastFlipTime = Time.time;
    }
    
    private bool IsWallAhead()
    {
        // Check depuis le centre du mob, plus bas pour éviter de se détecter
        Vector2 rayOrigin = (Vector2)transform.position;
        Vector2 rayDirection = Vector2.right * moveDirection;
        
        // Utiliser le layer mask correctement
        RaycastHit2D hit = Physics2D.Raycast(
            rayOrigin, 
            rayDirection, 
            edgeCheckDistance, 
            groundLayer
        );
        
        // Ignorer notre propre collider
        if (hit.collider != null && hit.collider.gameObject == gameObject)
        {
            return false;
        }
        
        // Debug - Rouge si mur détecté, vert sinon
        Debug.DrawRay(rayOrigin, rayDirection * edgeCheckDistance, hit.collider != null ? Color.red : Color.green);
        
        return hit.collider != null;
    }
    
    private bool IsGroundAhead()
    {
        // Check plus loin devant pour détecter les trous
        Vector2 rayOrigin = (Vector2)transform.position + Vector2.right * moveDirection * (edgeCheckDistance * 1.5f);
        Vector2 rayDirection = Vector2.down;
        
        RaycastHit2D hit = Physics2D.Raycast(
            rayOrigin, 
            rayDirection, 
            groundCheckDistance * 5f, 
            groundLayer
        );
        
        // Ignorer notre propre collider
        if (hit.collider != null && hit.collider.gameObject == gameObject)
        {
            // Si on se détecte, chercher le prochain collider
            RaycastHit2D[] hits = Physics2D.RaycastAll(rayOrigin, rayDirection, groundCheckDistance * 5f, groundLayer);
            foreach (var h in hits)
            {
                if (h.collider.gameObject != gameObject)
                {
                    hit = h;
                    break;
                }
            }
        }
        
        // Debug - Vert si sol détecté, rouge si vide
        Debug.DrawRay(rayOrigin, rayDirection * (groundCheckDistance * 5f), hit.collider != null ? Color.green : Color.red);
        
        return hit.collider != null;
    }
    #endregion
    
    #region Combat
    public void TakeDamageFromAbove(Vector2 attackerPosition)
    {
        if (isDead || isDying)
            return;
        
        currentHealth--;
        
        if (currentHealth <= 0)
        {
            Die();
        }
    }
    
    private void Die()
    {
        if (isDead)
            return;
        
        isDead = true;
        isDying = true;
        deathTimer = 0f;
        
        // Disable physics
        rb.linearVelocity = Vector2.zero;
        rb.bodyType = RigidbodyType2D.Kinematic;
        boxCollider.enabled = false;
        
        // Notify quest system via Enemy component
        Enemy enemyComponent = GetComponent<Enemy>();
        if (enemyComponent != null && QuestManager.Instance != null)
        {
            QuestManager.Instance.OnEnemyKilled(enemyComponent.EnemyType);
        }
        
        Debug.Log($"{mobData.mobName} killed!");
    }
    
    private void ApplyKnockback(Vector2 direction)
    {
        if (isDead || isDying)
            return;
        
        rb.linearVelocity = direction * config.knockbackForce;
    }
    #endregion
    
    #region Collision Detection
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isDead || isDying)
            return;
        
        if (collision.gameObject.CompareTag("Player"))
        {
            // Check if player is above (stomping)
            Vector2 contactNormal = collision.contacts[0].normal;
            
            if (contactNormal.y < -0.5f)
            {
                // Player stomped on mob
                TakeDamageFromAbove(collision.transform.position);
                
                // Bounce player
                Rigidbody2D playerRb = collision.gameObject.GetComponent<Rigidbody2D>();
                if (playerRb != null)
                {
                    playerRb.linearVelocity = new Vector2(playerRb.linearVelocity.x, config.bounceForce);
                }
            }
            else
            {
                // Side collision - knockback player
                Vector2 knockbackDirection = (collision.transform.position - transform.position).normalized;
                knockbackDirection.y = 0.5f;
                
                Rigidbody2D playerRb = collision.gameObject.GetComponent<Rigidbody2D>();
                if (playerRb != null)
                {
                    playerRb.linearVelocity = knockbackDirection * config.knockbackForce;
                }
            }
        }
    }
    #endregion
    
    #region Animation
    private void UpdateAnimation()
    {
        if (mobData.runSprites == null || mobData.runSprites.Length == 0)
            return;
        
        animationTimer += Time.deltaTime;
        
        if (animationTimer >= mobData.animationSpeed)
        {
            animationTimer = 0f;
            currentFrame = (currentFrame + 1) % mobData.runSprites.Length;
            spriteRenderer.sprite = mobData.runSprites[currentFrame];
        }
    }
    
    private void HandleDeathAnimation()
    {
        deathTimer += Time.deltaTime;
        
        if (mobData.dieSprites != null && mobData.dieSprites.Length > 0)
        {
            int frame = Mathf.FloorToInt((deathTimer / deathDuration) * mobData.dieSprites.Length);
            frame = Mathf.Min(frame, mobData.dieSprites.Length - 1);
            spriteRenderer.sprite = mobData.dieSprites[frame];
        }
        
        // Fade out
        Color color = spriteRenderer.color;
        color.a = 1f - (deathTimer / deathDuration);
        spriteRenderer.color = color;
        
        if (deathTimer >= deathDuration)
        {
            Destroy(gameObject);
        }
    }
    #endregion
    
    #region Debug
    private void OnDrawGizmosSelected()
    {
        // Draw patrol range
        Gizmos.color = Color.yellow;
        Vector3 start = Application.isPlaying ? startPosition : transform.position;
        float distance = Application.isPlaying ? patrolDistance : 5f;
        Gizmos.DrawLine(start + Vector3.left * distance, start + Vector3.right * distance);
        
        // Draw ground check
        Gizmos.color = Color.red;
        Vector3 rayOrigin = transform.position + Vector3.right * moveDirection * edgeCheckDistance;
        Gizmos.DrawRay(rayOrigin, Vector3.down * groundCheckDistance * 2f);
        
        // Draw wall check
        Gizmos.color = Color.blue;
        Vector3 wallOrigin = transform.position + Vector3.up * 0.5f;
        Gizmos.DrawRay(wallOrigin, Vector3.right * moveDirection * edgeCheckDistance);
    }
    #endregion
}