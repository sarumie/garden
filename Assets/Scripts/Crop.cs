using UnityEngine;

public class Crop : MonoBehaviour
{
    [Header("Crop Settings")]
    public string cropName = "Crop";
    
    void Start()
    {
        Collider2D collider = GetComponent<Collider2D>();
        if (collider == null)
        {
            CircleCollider2D triggerCollider = gameObject.AddComponent<CircleCollider2D>();
            triggerCollider.isTrigger = true;
            triggerCollider.radius = 0.5f;
        }
        else
        {
            collider.isTrigger = true;
        }
    }
}

