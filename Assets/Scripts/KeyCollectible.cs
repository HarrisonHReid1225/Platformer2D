using UnityEngine;

public class KeyCollectible : MonoBehaviour
{
    [SerializeField] private string playerTag = "Player";

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Check if the object entering the trigger is the player
        if (other.CompareTag(playerTag))
        {
            // Notify the manager to unlock the door
            LevelManager.Instance.CollectKey();
            
            // Destroy the key game object so it disappears
            Destroy(gameObject);
        }
    }
}