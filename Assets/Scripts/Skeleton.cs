using UnityEngine;

public class Monster : MonoBehaviour
{
    [Header("Monster Settings")]
    public float moveSpeed = 2f;
    public float patrolDistance = 3f;
    
    private Vector3 startPosition;
    private bool movingRight = true;
    private Rigidbody2D rb;
    private Animator animator;
    
    private const string ANIM_IS_WALK = "IsWalk";
    
    void Start()
    {
        startPosition = transform.position;
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        
        if (rb == null)
        {
            rb = gameObject.AddComponent<Rigidbody2D>();
            rb.gravityScale = 0;
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        }
        
        if (GetComponent<Collider2D>() == null)
        {
            BoxCollider2D collider = gameObject.AddComponent<BoxCollider2D>();
            collider.size = new Vector2(0.8f, 0.8f);
        }
    }
    
    void Update()
    {
        if (patrolDistance > 0)
        {
            float distance = transform.position.x - startPosition.x;
            
            if (distance > patrolDistance)
            {
                movingRight = false;
            }
            else if (distance < -patrolDistance)
            {
                movingRight = true;
            }
            
            Vector2 moveDirection = movingRight ? Vector2.right : Vector2.left;
            rb.linearVelocity = moveDirection * moveSpeed;
        }
        
        UpdateAnimator();
    }
    
    void UpdateAnimator()
    {
        if (animator == null) return;
        
        bool isWalking = rb.linearVelocity.magnitude > 0.1f;
        animator.SetBool(ANIM_IS_WALK, isWalking);
    }
}

