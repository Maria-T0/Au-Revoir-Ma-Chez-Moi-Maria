using UnityEngine;
using UnityEngine;

public class BatteryEnabled : MonoBehaviour
{
  
    [SerializeField] private float detectionRange = 5f;
    private bool batteryCollected = false;
    
    // Static variable to track if battery was collected (persists even after object is destroyed)
    public static bool isBatteryCollected = false;

    private void Awake()
    {
        isBatteryCollected = false;
    }

    // Check if player is close and presses E to collect battery
    public bool IsBatteryCollected()
    {
        return batteryCollected;
    }

    // Called by PlayerMovement when player presses E near this battery
    public void CollectBattery()
    {
        if (!batteryCollected)
        {
            batteryCollected = true;
            isBatteryCollected = true;
            Destroy(gameObject);
        }
    }

    // Check if player is within detection range
    public bool IsPlayerInRange(Vector3 playerPosition)
    {
        return Vector3.Distance(transform.position, playerPosition) <= detectionRange;
    }
}
