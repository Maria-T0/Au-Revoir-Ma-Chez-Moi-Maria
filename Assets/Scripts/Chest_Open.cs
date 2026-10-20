using UnityEngine;

public class Chest_Open : MonoBehaviour
{
    public Transform chestLid;
    public GameObject battery;
    public float detectionRange = 5f;
    public bool ChestOpened = false;
    private bool playerInRange = false;

    void Start()
    {
        // Battery is hidden until the chest is opened.
        if (battery != null)
        {
            battery.SetActive(false);
        }
    }

    void Update()
    {
        // Check if player is within range using OverlapSphere.
        Collider[] playersInRange = Physics.OverlapSphere(transform.position, detectionRange);
        playerInRange = false;

        foreach (Collider collider in playersInRange)
        {
            if (collider.CompareTag("Player"))
            {
                playerInRange = true;
                break;
            }
        }

        // If player is in range and presses E, open the chest.
        if (!ChestOpened && playerInRange && Input.GetKeyDown(KeyCode.E))
        {
            openChest();
        }
    }

    private void openChest()
    {
        ChestOpened = true;

        if (chestLid != null)
        {
            Destroy(chestLid.gameObject);
        }

        // Show and enable the battery for collection.
        if (battery != null)
        {
            battery.SetActive(true);
            Debug.Log("Chest opened! Battery is now visible.");
        }
    }
}
                    