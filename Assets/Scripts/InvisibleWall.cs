using UnityEngine;

public class InvisibleWall : MonoBehaviour
{
    [Header("Wall Settings")]
    [Tooltip("Optional: Set a specific size for the BoxCollider2D")]
    public Vector2 wallSize = Vector2.one;
    
    [Tooltip("If true, automatically creates a BoxCollider2D on Start")]
    public bool autoCreateCollider = false;
    
    void Start()
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            sr.enabled = false;
        }
        
        if (autoCreateCollider && GetComponent<Collider2D>() == null)
        {
            BoxCollider2D collider = gameObject.AddComponent<BoxCollider2D>();
            collider.size = wallSize;
        }
        
        if (GetComponent<Collider2D>() == null)
        {
            Debug.LogWarning($"InvisibleWall on {gameObject.name} has no Collider2D! Please add one manually.");
        }
    }
    
    public static GameObject CreateWall(Vector2 position, Vector2 size, string name = "InvisibleWall")
    {
        GameObject wall = new GameObject(name);
        wall.transform.position = position;
        
        BoxCollider2D collider = wall.AddComponent<BoxCollider2D>();
        collider.size = size;
        
        wall.AddComponent<InvisibleWall>();
        
        return wall;
    }
}

