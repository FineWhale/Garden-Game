using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Collider2D))]
[RequireComponent(typeof(Rigidbody2D))]
public class CowAndSheep : MonoBehaviour
{
    [Header("Animal Settings")]
    public AudioClip animalSound;
    public float soundInterval = 5f;
    public float animationSpeed = 1f;

    [Header("Emote Settings")]
    public GameObject heartEmotePrefab;
    public GameObject heartbreakEmotePrefab;
    public Vector3 emoteOffset = new Vector3(0, 1f, 0);
    public float emoteDuration = 2f;

    private Animator animator;
    private AudioSource audioSource;
    private float nextSoundTime = 0f;
    private GameObject currentEmote;

    void Awake()
    {
        animator = GetComponent<Animator>();
        if (animator != null)
            animator.speed = animationSpeed;

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
        audioSource.playOnAwake = false;

        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;

        Collider2D collider = GetComponent<Collider2D>();
        collider.isTrigger = false;

        if (gameObject.tag != "Animal")
            gameObject.tag = "Animal";
    }

    void Update()
    {
        // Make sound periodically
        if (Time.time >= nextSoundTime)
        {
            PlaySound();
            nextSoundTime = Time.time + soundInterval;
        }
    }

    public void PlaySound()
    {
        if (animalSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(animalSound, 0.5f);
            Debug.Log($"Animal sound playing!");
        }
    }

    public void ShowHeartEmote()
    {
        ShowEmote("Heart");
    }

    public void OnAttacked()
    {
        Debug.Log("Animal got attacked!");
        ShowEmote("Heartbreak");

        if (animalSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(animalSound, 0.5f);
        }
    }

    void ShowEmote(string emoteType)
    {
        // Destroy previous emote if exists
        if (currentEmote != null)
        {
            Destroy(currentEmote);
        }

        GameObject emotePrefab = emoteType == "Heart" ? heartEmotePrefab : heartbreakEmotePrefab;

        if (emotePrefab != null)
        {
            // Spawn emote at world position
            Vector3 emotePosition = transform.position + emoteOffset;
            currentEmote = Instantiate(emotePrefab, emotePosition, Quaternion.identity);

            // Make it always face camera
            currentEmote.transform.rotation = Quaternion.identity;

            // Destroy after 2 seconds
            StartCoroutine(DestroyEmoteAfterDelay(currentEmote, emoteDuration));
        }
        else
        {
            Debug.Log($"[{emoteType} Emote] - No prefab assigned!");
        }
    }

    IEnumerator DestroyEmoteAfterDelay(GameObject emote, float delay)
    {
        yield return new WaitForSeconds(delay);
        if (emote != null)
        {
            Destroy(emote);
        }
    }
}
