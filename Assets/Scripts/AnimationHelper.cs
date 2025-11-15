using UnityEngine;

public class AnimationHelper : MonoBehaviour
{
    [Header("Animation Info")]
    [Tooltip("Total frames in animation sequence")]
    [SerializeField] private int totalFrames = 8;
    
    [Tooltip("Playback speed (frames per second)")]
    [SerializeField] private float fps = 8f;

    [Header("Direction Info")]
    [Tooltip("Directions, e.g. 4 for NES, 8 for isometric")]
    [SerializeField] private int directions = 8;

    [Tooltip("True = sprites laid out by row (direction per row)")]
    [SerializeField] private bool rowsByDirection = false;
    
    public int FrameCount => totalFrames;
    public float FramesPerSecond => fps;
    public int DirectionCount => directions;
    public bool SpritesInRows => rowsByDirection;
}
