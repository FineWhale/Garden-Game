using UnityEngine;
using System.Collections;

public class Skeleton : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 2f;
    public float detectionRange = 5f;
    public float attackRange = 1f;

    [Header("Combat Settings")]
    public int maxHits = 3;
    public float attackCooldown = 1f;
    public float respawnTime = 10f;
    public float deathAnimationLength = 0.5f;

    [Header("Audio")]
    public AudioClip attackSound;
    public AudioClip hurtSound;
    public AudioClip deathSound;

    private Transform player;
    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private AudioSource audioSource;
    private RuntimeAnimatorController animatorController;
    private Vector3 startPosition;
    private int hitCount = 0;
    private bool isDead = false;
    private float lastAttackTime = 0f;
    private bool isAttacking = false;

    void Start()
    {
        startPosition = transform.position;
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        audioSource = GetComponent<AudioSource>();

        if (animator != null)
        {
            animatorController = animator.runtimeAnimatorController;
        }

        if (rb == null)
        {
            rb = gameObject.AddComponent<Rigidbody2D>();
        }

        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;

        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }

        audioSource.playOnAwake = false;

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
            Debug.Log("Skeleton found player!");
        }
        else
        {
            Debug.LogError("Skeleton can't find Player! Check Player tag.");
        }

        if (gameObject.tag != "Monster")
            gameObject.tag = "Monster";
    }

    void Update()
    {
        if (isDead || player == null)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        float distanceToPlayer = Vector2.Distance(transform.position, player.position);

        if (distanceToPlayer <= detectionRange)
        {
            if (distanceToPlayer <= attackRange)
            {
                rb.linearVelocity = Vector2.zero;

                if (Time.time >= lastAttackTime + attackCooldown)
                {
                    AttackPlayer();
                    lastAttackTime = Time.time;
                }
            }
            else
            {
                Vector2 direction = (player.position - transform.position).normalized;
                rb.linearVelocity = direction * moveSpeed;

                if (spriteRenderer != null)
                {
                    spriteRenderer.flipX = direction.x < 0;
                }
            }
        }
        else
        {
            rb.linearVelocity = Vector2.zero;
        }

        if (animator != null && !isDead)
        {
            animator.SetBool("IsWalk", rb.linearVelocity.magnitude > 0.1f);
        }
    }

    void AttackPlayer()
    {
        if (isAttacking) return;

        Debug.Log("Skeleton attacking player!");
        isAttacking = true;

        if (attackSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(attackSound, 0.5f);
        }

        PlayerMovement playerMovement = player.GetComponent<PlayerMovement>();
        if (playerMovement != null)
        {
            Vector2 knockbackDir = (player.position - transform.position).normalized;
            playerMovement.GetHurt(knockbackDir);
        }

        StartCoroutine(ResetAttackFlag());
    }

    IEnumerator ResetAttackFlag()
    {
        yield return new WaitForSeconds(0.1f);
        isAttacking = false;
    }

    public void TakeDamage()
    {
        if (isDead) return;

        hitCount++;
        Debug.Log($"Skeleton hit! {hitCount}/{maxHits}");

        if (hurtSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(hurtSound, 0.5f);
        }

        if (player != null)
        {
            Vector2 knockbackDir = (transform.position - player.position).normalized;
            StartCoroutine(Knockback(knockbackDir));
        }

        if (hitCount >= maxHits)
        {
            Die();
        }
    }

    IEnumerator Knockback(Vector2 direction)
    {
        rb.linearVelocity = direction * 3f;
        yield return new WaitForSeconds(0.2f);
        rb.linearVelocity = Vector2.zero;
    }

    void Die()
    {
        isDead = true;
        rb.linearVelocity = Vector2.zero;
        Debug.Log("Skeleton died - playing death animation");

        if (deathSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(deathSound, 0.6f);
        }

        Collider2D col = GetComponent<Collider2D>();
        if (col != null)
            col.enabled = false;

        if (animator != null)
        {
            animator.SetBool("IsWalk", false);
            animator.SetTrigger("Death");
        }

        StartCoroutine(HandleDeath());
    }

    IEnumerator HandleDeath()
    {
        yield return new WaitForSeconds(deathAnimationLength);

        if (spriteRenderer != null)
            spriteRenderer.enabled = false;

        if (animator != null)
            animator.enabled = false;

        yield return new WaitForSeconds(respawnTime - deathAnimationLength);

        transform.position = startPosition;
        transform.rotation = Quaternion.identity;
        hitCount = 0;

        if (spriteRenderer != null)
        {
            spriteRenderer.enabled = true;
            Color c = spriteRenderer.color;
            c.a = 1f;
            spriteRenderer.color = c;
        }

        Collider2D col = GetComponent<Collider2D>();
        if (col != null)
            col.enabled = true;

        if (animator != null)
        {
            animator.runtimeAnimatorController = null;
            animator.runtimeAnimatorController = animatorController;
            animator.enabled = true;
        }

        isDead = false;
        Debug.Log("Skeleton respawned!");
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
