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

    private Animator animator;
    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Vector2 moveDirection;
    private bool isMoving;
    private bool isHurt = false;
    private Bounds tilemapBounds;

    void Start()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (tilemap != null)
        {
            tilemap.CompressBounds();
            tilemapBounds = tilemap.localBounds;
        }
    }

    void Update()
    {
        if (isHurt) return; 

        moveDirection.x = Input.GetAxisRaw("Horizontal");
        moveDirection.y = Input.GetAxisRaw("Vertical");
        isMoving = moveDirection.sqrMagnitude > 0.01f;

        if (animator != null)
            animator.SetBool("IsMoving", isMoving);

        if (spriteRenderer != null && Mathf.Abs(moveDirection.x) > 0.01f)
            spriteRenderer.flipX = (moveDirection.x < 0f);
    }

    void FixedUpdate()
    {
        if (isHurt) return;

        Vector2 newPos = rb.position + moveDirection.normalized * moveSpeed * Time.fixedDeltaTime;
        if (tilemap != null)
        {
            newPos.x = Mathf.Clamp(newPos.x, tilemapBounds.min.x + boundaryPadding, tilemapBounds.max.x - boundaryPadding);
            newPos.y = Mathf.Clamp(newPos.y, tilemapBounds.min.y + boundaryPadding, tilemapBounds.max.y - boundaryPadding);
        }
        rb.MovePosition(newPos);
    }

    public void GetHurt(Vector2 knockbackDirection)
    {
        if (!isHurt)
            StartCoroutine(HurtRoutine(knockbackDirection));
    }

    private IEnumerator HurtRoutine(Vector2 knockbackDirection)
    {
        isHurt = true;
        if (animator != null)
            animator.SetBool("IsHurt", true);
        Vector2 knockback = knockbackDirection.normalized * knockbackForce;
        float elapsed = 0f;

        while (elapsed < hurtDuration)
        {
            rb.linearVelocity = knockback;
            elapsed += Time.deltaTime;
            yield return null;
        }
        rb.linearVelocity = Vector2.zero;

        if (animator != null)
            animator.SetBool("IsHurt", false);
        isHurt = false;
    }
}
