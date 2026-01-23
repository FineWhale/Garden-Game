using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Collider2D))]
public class Crop : MonoBehaviour
{
    [Header("Crop Settings")]
    public string cropName = "Crop";
    public float respawnTime = 10f;

    private SpriteRenderer spriteRenderer;
    private Collider2D cropCollider;
    private bool isCollected = false;

    private void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        cropCollider = GetComponent<Collider2D>();
        cropCollider.isTrigger = true;

        if (gameObject.tag != "Crop")
            gameObject.tag = "Crop";
    }

    public bool IsCollected()
    {
        return isCollected;
    }

    public void Collect()
    {
        if (isCollected) return;

        isCollected = true;
        Debug.Log($"Collected {cropName}!");

        // Hide the crop
        if (spriteRenderer != null)
            spriteRenderer.enabled = false;

        if (cropCollider != null)
            cropCollider.enabled = false;

        // Respawn after delay
        StartCoroutine(RespawnCrop());
    }

    IEnumerator RespawnCrop()
    {
        yield return new WaitForSeconds(respawnTime);

        // Show crop again
        if (spriteRenderer != null)
            spriteRenderer.enabled = true;

        if (cropCollider != null)
            cropCollider.enabled = true;

        isCollected = false;
        Debug.Log($"{cropName} respawned!");
    }
}
