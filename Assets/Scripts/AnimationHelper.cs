using UnityEngine;

public class AnimationHelper : MonoBehaviour
{
    [Header("Animation Info")]
    [Tooltip("Number of frames in the animation")]
    public int frameCount = 8;
    
    [Tooltip("Frames per second for the animation")]
    public float framesPerSecond = 8f;
    
    [Header("Direction Info")]
    [Tooltip("Number of directions (typically 4 or 8)")]
    public int directionCount = 8;
    
    [Tooltip("If true, sprites are arranged in rows (each row is a direction)")]
    public bool spritesInRows = false;
}

