using UnityEngine;
using UnityEngine.Tilemaps;

public class CameraFollow : MonoBehaviour
{
    [Header("Target")]
    public Transform target;
    
    [Header("Follow Settings")]
    public float smoothing = 0.125f;
    public Vector3 offset = new Vector3(0, 0, -10);
    
    [Header("Boundaries")]
    public Tilemap tilemap;
    public float boundaryPadding = 1f;
    
    private Camera cam;
    private Bounds tilemapBounds;
    private Bounds cameraBounds;
    
    void Start()
    {
        cam = GetComponent<Camera>();
        cam.aspect = 16f / 9f;
        
        if (target == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                target = player.transform;
            }
        }
        
        if (tilemap == null)
        {
            tilemap = FindAnyObjectByType<Tilemap>();
        }
        
        CalculateBounds();
    }
    
    void FixedUpdate()
    {
        if (target == null) return;
        
        Vector3 targetPosition = target.position + offset;
        
        if (tilemap != null)
        {
            targetPosition.x = Mathf.Clamp(targetPosition.x, cameraBounds.min.x, cameraBounds.max.x);
            targetPosition.y = Mathf.Clamp(targetPosition.y, cameraBounds.min.y, cameraBounds.max.y);
        }
        
        targetPosition.z = transform.position.z;
        
        if (transform.position != targetPosition)
        {
            transform.position = Vector3.Lerp(transform.position, targetPosition, smoothing);
        }
    }
    
    void CalculateBounds()
    {
        if (tilemap == null || cam == null) return;
        
        tilemap.CompressBounds();
        tilemapBounds = tilemap.localBounds;
        
        float cameraHeight = cam.orthographicSize * 2f;
        float cameraWidth = cameraHeight * cam.aspect;
        
        cameraBounds = new Bounds(
            tilemapBounds.center,
            new Vector3(
                tilemapBounds.size.x - cameraWidth + boundaryPadding * 2,
                tilemapBounds.size.y - cameraHeight + boundaryPadding * 2,
                tilemapBounds.size.z
            )
        );
    }
    
    void OnDrawGizmosSelected()
    {
        if (tilemap == null) return;
        
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(tilemapBounds.center, tilemapBounds.size);
        
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube(cameraBounds.center, cameraBounds.size);
    }
}

