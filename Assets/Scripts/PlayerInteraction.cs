using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    [Header("Collection")]
    public int cropCount = 0;
    
    private PlayerMovement playerMovement;
    
    void Start()
    {
        playerMovement = GetComponent<PlayerMovement>();
    }
    
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Crop"))
        {
            CollectCrop(other.gameObject);
        }
        
        if (other.CompareTag("Animal"))
        {
            Animal animal = other.GetComponent<Animal>();
            if (animal != null)
            {
                animal.PlaySound();
            }
        }
    }
    
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Monster"))
        {
            HandleMonsterCollision(collision);
        }
    }
    
    void CollectCrop(GameObject crop)
    {
        cropCount++;
        Debug.Log($"Crop harvested: {cropCount}");
        Destroy(crop);
    }
    
    void HandleMonsterCollision(Collision2D collision)
    {
        Debug.Log("Player is hurt");
        
        Vector2 knockbackDirection = (transform.position - collision.transform.position).normalized;
        
        if (playerMovement != null)
        {
            playerMovement.GetHurt(knockbackDirection);
        }
    }
}

