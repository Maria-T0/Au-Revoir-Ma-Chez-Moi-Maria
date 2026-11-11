using UnityEngine;
public class BatteryEnabled : MonoBehaviour
{
  
    [SerializeField] private float detectionRange = 5f;
    [SerializeField] private AudioSource pickupSound;
    private bool batteryCollected = false;
    
    // Static variable to track if battery was collected (persists even after object is destroyed)
    public static bool isBatteryCollected = false;

    private void Awake()
    {
        isBatteryCollected = false;
        Debug.Log("BatteryEnabled: Battery initialized and collection state reset.", this);
    }

    // Check if player is close and presses E to collect battery
    public bool IsBatteryCollected()
    {
        return batteryCollected;
        Debug.Log("BatteryEnabled: Checking if battery is collected: " + batteryCollected, this);
    }

    // Called by PlayerMovement when player presses E near this battery
    public void CollectBattery()
    {
        if (!batteryCollected)
        {
            batteryCollected = true;
            isBatteryCollected = true;
            Debug.Log("BatteryEnabled: Battery collected.", this);
            InteractionAudio.Play(pickupSound, transform.position, transform);
            Destroy(gameObject);
        }
    }

    // Check if player is within detection range
    public bool IsPlayerInRange(Vector3 playerPosition)
    {
        return Vector3.Distance(transform.position, playerPosition) <= detectionRange;
    }
}
