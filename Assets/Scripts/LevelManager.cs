using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance { get; private set; }

    [Header("Level Settings")]
    [SerializeField] private GameObject goalObject;
    
    private bool hasKey = false;

    private void Awake()
    {
        // Simple Singleton pattern so any script can easily check or update the level state
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        // Ensure the goal is hidden at the start of the level
        if (goalObject != null)
        {
            goalObject.SetActive(false);
        }
        else
        {
            Debug.LogWarning("Goal Object not assigned to the LevelManager!");
        }
    }

    public void CollectKey()
    {
        hasKey = true;
        Debug.Log("Key collected! The path is open.");
        
        // Reveal the goal area
        if (goalObject != null)
        {
            goalObject.SetActive(true);
        }
    }
    
    public bool IsGoalUnlocked()
    {
        return hasKey;
    }
}