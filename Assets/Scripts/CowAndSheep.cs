using UnityEngine;

[RequireComponent(typeof(Collider2D))]
[RequireComponent(typeof(Rigidbody2D))]
public class CowAndSheep : MonoBehaviour
{
    [Header("Animal Settings")]
    public string animalSound = "Moo";
    public float animationSpeed = 1f;

    private Animator animator;

    void Awake()
    {
        animator = GetComponent<Animator>();
        if (animator != null)
            animator.speed = animationSpeed;

        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;

        Collider2D collider = GetComponent<Collider2D>();
        collider.isTrigger = false; // Solid physical blocking
        if (gameObject.tag != "Animal")
            gameObject.tag = "Animal";
    }

    public void PlaySound()
    {
        Debug.Log(animalSound);
    }
}
