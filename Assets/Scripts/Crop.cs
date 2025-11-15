using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class Crop : MonoBehaviour
{
    [Header("Crop Settings")]
    public string cropName = "Crop";

    private void Awake()
    {
        Collider2D col = GetComponent<Collider2D>();
        col.isTrigger = true;

        if (gameObject.tag != "Crop")
            gameObject.tag = "Crop";

        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null) Destroy(rb);
    }
}
