using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;
    
    [Header("Boundaries")]
    public Tilemap tilemap;
    public float boundaryPadding = 0.5f;
    
    [Header("Hurt Settings")]
    public float hurtDuration = 0.5f;
    public float knockbackForce = 5f;
    public float knockbackDuration = 0.2f;
    
    private Animator animator;
    private Rigidbody2D rb;
    private Vector2 moveDirection;
    private bool isMoving;
    private bool isHurt = false;
    private Bounds tilemapBounds;
    
    private const string ANIM_DIRECTION_X = "DirectionX";
    private const string ANIM_DIRECTION_Y = "DirectionY";
    private const string ANIM_IS_MOVING = "IsMoving";
    private const string ANIM_IS_HURT = "IsHurt";
    
    void Start()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        
        if (rb == null)
        {
            rb = gameObject.AddComponent<Rigidbody2D>();
            rb.gravityScale = 0;
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        }
        
        if (tilemap == null)
        {
            tilemap = FindAnyObjectByType<Tilemap>();
        }
        
        if (tilemap != null)
        {
            tilemap.CompressBounds();
            tilemapBounds = tilemap.localBounds;
        }
    }
    
    void Update()
    {
        HandleInput();
        UpdateAnimator();
    }
    
    void FixedUpdate()
    {
        MovePlayer();
    }
    
    void HandleInput()
    {
        if (isHurt)
        {
            isMoving = false;
            return;
        }
        
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");
        
        moveDirection = new Vector2(horizontal, vertical).normalized;
        isMoving = moveDirection.magnitude > 0.1f;
    }
    
    void MovePlayer()
    {
        if (isHurt) return;
        
        if (isMoving)
        {
            Vector2 newPosition = rb.position + moveDirection * moveSpeed * Time.fixedDeltaTime;
            
            if (tilemap != null)
            {
                newPosition.x = Mathf.Clamp(newPosition.x, 
                    tilemapBounds.min.x + boundaryPadding, 
                    tilemapBounds.max.x - boundaryPadding);
                newPosition.y = Mathf.Clamp(newPosition.y, 
                    tilemapBounds.min.y + boundaryPadding, 
                    tilemapBounds.max.y - boundaryPadding);
            }
            
            rb.MovePosition(newPosition);
        }
    }
    
    void UpdateAnimator()
    {
        if (animator == null) return;
        
        animator.SetFloat(ANIM_DIRECTION_X, moveDirection.x);
        animator.SetFloat(ANIM_DIRECTION_Y, moveDirection.y);
        animator.SetBool(ANIM_IS_MOVING, isMoving);
        animator.SetBool(ANIM_IS_HURT, isHurt);
    }
    
    public void GetHurt(Vector2 knockbackDirection)
    {
        if (isHurt) return;
        
        isHurt = true;
        rb.linearVelocity = knockbackDirection.normalized * knockbackForce;
        
        StartCoroutine(HandleKnockback());
        StartCoroutine(ResetHurtState());
    }
    
    private IEnumerator HandleKnockback()
    {
        yield return new WaitForSeconds(knockbackDuration);
        rb.linearVelocity = Vector2.zero;
    }
    
    private IEnumerator ResetHurtState()
    {
        yield return new WaitForSeconds(hurtDuration);
        isHurt = false;
    }
}
