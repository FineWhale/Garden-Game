using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    [Header("Collection")]
    public int cropCount = 0;

    private PlayerMovement playerMovement;

    private void Start()
    {
        playerMovement = GetComponent<PlayerMovement>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Trigger detected with: " + other.name);

        if (other.CompareTag("Crop"))
        {
            Crop crop = other.GetComponent<Crop>();
            if (crop != null)
            {
                cropCount++;
                Debug.Log($"Collected crop: {crop.cropName}, total: {cropCount}");
                Destroy(other.gameObject);
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Animal"))
        {
            CowAndSheep animal = collision.gameObject.GetComponent<CowAndSheep>();
            if (animal != null)
                animal.PlaySound();
        }

        if (collision.gameObject.CompareTag("Monster"))
        {
            Debug.Log("Player is hurt by monster!");
            Vector2 knockbackDirection = (transform.position - collision.transform.position).normalized;
            if (playerMovement != null)
                playerMovement.GetHurt(knockbackDirection);
        }
    }
}
