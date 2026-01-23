using UnityEngine;
using System.Collections;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;

    [Header("Health Settings")]
    public int maxHealth = 5;
    public float invincibilityTime = 1f;
    public float knockbackForce = 5f;

    [Header("Combat Settings")]
    public float attackRange = 1.5f;
    public LayerMask enemyLayer;

    [Header("Audio")]
    public AudioClip footstepSound;
    public AudioClip attackSound;
    public AudioClip hurtSound;
    public float footstepInterval = 0.5f;

    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private AudioSource audioSource;
    private Vector2 movement;
    private int currentHealth;
    private bool isInvincible = false;
    private bool isKnockedBack = false;
    private float footstepTimer;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        audioSource = GetComponent<AudioSource>();

        if (rb == null)
        {
            rb = gameObject.AddComponent<Rigidbody2D>();
        }

        rb.gravityScale = 0;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;

        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        audioSource.playOnAwake = false;
        currentHealth = maxHealth;
        footstepTimer = footstepInterval;

        // FORCE SPRITE VISIBLE ON START
        if (spriteRenderer != null)
        {
            spriteRenderer.enabled = true;
            Color c = spriteRenderer.color;
            c.a = 1f;
            spriteRenderer.color = c;
        }
    }

    void Update()
    {
        if (isKnockedBack) return;

        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");
        movement = movement.normalized;

        // Only set animator parameters if they exist
        if (animator != null && animator.runtimeAnimatorController != null)
        {
            foreach (var param in animator.parameters)
            {
                if (param.name == "Horizontal")
                    animator.SetFloat("Horizontal", movement.x);
                else if (param.name == "Vertical")
                    animator.SetFloat("Vertical", movement.y);
                else if (param.name == "Speed")
                    animator.SetFloat("Speed", movement.magnitude);
            }
        }

        if (spriteRenderer != null && movement.x != 0)
        {
            spriteRenderer.flipX = movement.x < 0;
        }

        // Play footsteps while walking
        if (movement.magnitude > 0.1f)
        {
            footstepTimer -= Time.deltaTime;
            if (footstepTimer <= 0)
            {
                if (footstepSound != null && audioSource != null)
                {
                    audioSource.PlayOneShot(footstepSound, 0.3f);
                }
                footstepTimer = footstepInterval;
            }
        }
        else
        {
            footstepTimer = footstepInterval;
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            PerformAttack();
        }
    }

    void FixedUpdate()
    {
        if (!isKnockedBack)
        {
            rb.linearVelocity = movement * moveSpeed;
        }
    }

    void PerformAttack()
    {
        if (animator != null)
        {
            animator.SetTrigger("Attack");
        }

        if (attackSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(attackSound, 0.5f);
        }

        // Detect enemies and animals in range
        Collider2D[] hitTargets = Physics2D.OverlapCircleAll(transform.position, attackRange);

        foreach (Collider2D target in hitTargets)
        {
            // Attack skeletons
            if (target.CompareTag("Monster"))
            {
                Skeleton skeleton = target.GetComponent<Skeleton>();
                if (skeleton != null)
                {
                    skeleton.TakeDamage();
                    Debug.Log("Player attacked skeleton!");
                }
            }

            // Attack animals (show heartbreak emote)
            if (target.CompareTag("Animal"))
            {
                CowAndSheep animal = target.GetComponent<CowAndSheep>();
                if (animal != null)
                {
                    animal.OnAttacked();
                    Debug.Log("Player attacked animal!");
                }
            }
        }
    }

    public void GetHurt(Vector2 knockbackDirection)
    {
        if (isInvincible) return;

        currentHealth--;
        Debug.Log($"Player hurt! Health: {currentHealth}/{maxHealth}");

        if (hurtSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(hurtSound, 0.6f);
        }

        if (currentHealth <= 0)
        {
            Die();
            return;
        }

        StartCoroutine(Knockback(knockbackDirection));
        StartCoroutine(InvincibilityFrames());
    }

    IEnumerator Knockback(Vector2 direction)
    {
        isKnockedBack = true;
        rb.linearVelocity = direction * knockbackForce;
        yield return new WaitForSeconds(0.3f);
        rb.linearVelocity = Vector2.zero;
        isKnockedBack = false;
    }

    IEnumerator InvincibilityFrames()
    {
        isInvincible = true;
        float elapsed = 0f;

        while (elapsed < invincibilityTime)
        {
            if (spriteRenderer != null)
            {
                // Blink by changing alpha instead of disabling
                Color c = spriteRenderer.color;
                c.a = (c.a == 1f) ? 0.5f : 1f;
                spriteRenderer.color = c;
            }
            yield return new WaitForSeconds(0.1f);
            elapsed += 0.1f;
        }

        // ALWAYS restore to full visibility
        if (spriteRenderer != null)
        {
            spriteRenderer.enabled = true;
            Color c = spriteRenderer.color;
            c.a = 1f;
            spriteRenderer.color = c;
        }

        isInvincible = false;
    }

    void Die()
    {
        Debug.Log("Player died!");
    }

    public int GetCurrentHealth()
    {
        return currentHealth;
    }

    public int GetMaxHealth()
    {
        return maxHealth;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
