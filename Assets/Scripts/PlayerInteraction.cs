using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    [Header("Collection")]
    public int cropCount = 0;

    [Header("Interaction Settings")]
    public float interactionRange = 1.5f;
    public KeyCode digKey = KeyCode.E;

    [Header("Audio")]
    public AudioClip digSound;

    private PlayerMovement playerMovement;
    private AudioSource audioSource;
    private Animator animator;

    private void Start()
    {
        playerMovement = GetComponent<PlayerMovement>();
        audioSource = GetComponent<AudioSource>();
        animator = GetComponent<Animator>();

        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
        }
    }

    private void Update()
    {
        // Dig action to collect crops
        if (Input.GetKeyDown(digKey))
        {
            PerformDig();
        }
    }

    void PerformDig()
    {
        // Trigger dig animation
        if (animator != null)
        {
            animator.SetTrigger("Dig");
        }

        Collider2D[] nearbyObjects = Physics2D.OverlapCircleAll(transform.position, interactionRange);

        bool foundCrop = false;
        foreach (Collider2D obj in nearbyObjects)
        {
            if (obj.CompareTag("Crop"))
            {
                Crop crop = obj.GetComponent<Crop>();
                if (crop != null && !crop.IsCollected())
                {
                    crop.Collect();
                    cropCount++;
                    foundCrop = true;
                    Debug.Log($"Dug up crop: {crop.cropName}, total: {cropCount}");

                    if (digSound != null && audioSource != null)
                    {
                        audioSource.PlayOneShot(digSound, 0.5f);
                    }
                    break;
                }
            }
        }

        if (!foundCrop)
        {
            Debug.Log("No crops nearby to dig!");
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Contact with animal shows heart emote
        if (collision.gameObject.CompareTag("Animal"))
        {
            CowAndSheep animal = collision.gameObject.GetComponent<CowAndSheep>();
            if (animal != null)
            {
                animal.PlaySound();
                animal.ShowHeartEmote();
            }
        }

        if (collision.gameObject.CompareTag("Monster"))
        {
            Debug.Log("Player is hurt by monster!");
            Vector2 knockbackDirection = (transform.position - collision.transform.position).normalized;
            if (playerMovement != null)
                playerMovement.GetHurt(knockbackDirection);
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, interactionRange);
    }
}
