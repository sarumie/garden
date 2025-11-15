using UnityEngine;

public class Animal : MonoBehaviour
{
    [Header("Animal Settings")]
    public string animalSound = "MOO";
    public float animationSpeed = 1f;
    
    private Animator animator;
    
    void Start()
    {
        animator = GetComponent<Animator>();
        
        Collider2D collider = GetComponent<Collider2D>();
        if (collider == null)
        {
            CircleCollider2D triggerCollider = gameObject.AddComponent<CircleCollider2D>();
            triggerCollider.isTrigger = true;
            triggerCollider.radius = 0.8f;
        }
        else
        {
            collider.isTrigger = true;
        }
        
        if (animator != null)
        {
            animator.speed = animationSpeed;
        }
    }
    
    public void PlaySound()
    {
        Debug.Log(animalSound);
    }
}

