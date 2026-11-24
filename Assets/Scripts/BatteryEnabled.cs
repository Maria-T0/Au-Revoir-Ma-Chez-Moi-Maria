using UnityEngine;
public class BatteryEnabled : MonoBehaviour
{
    // Tracks battery collection and exposes it to other gameplay systems.
  
    [SerializeField] private float detectionRange = 5f;
    [SerializeField] private AudioSource pickupSound;
    private bool batteryCollected = false;
    
    // Static variable to track if battery was collected (persists even after object is destroyed)
    public static bool isBatteryCollected = false;

    private void Awake()
    {
        // Reset the shared state when a new scene starts.
        isBatteryCollected = false;
        Debug.Log("BatteryEnabled: Battery initialized and collection state reset.", this);
    }

    // Check if player is close and presses E to collect battery
    public bool IsBatteryCollected()
    {
        // Return this battery object's local collection state.
        return batteryCollected;
        Debug.Log("BatteryEnabled: Checking if battery is collected: " + batteryCollected, this);
    }

    // Called by PlayerMovement when player presses E near this battery
    public void CollectBattery()
    {
        // Mark the battery collected, play its sound, and remove it from the scene.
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
        // Check whether the player is close enough to interact with this battery.
        return Vector3.Distance(transform.position, playerPosition) <= detectionRange;
    }
}
