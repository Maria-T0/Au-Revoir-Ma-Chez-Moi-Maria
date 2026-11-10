using UnityEngine;
using UnityEngine;

public class Chest_Open : MonoBehaviour
{
    public Transform chestLid;
    public GameObject battery;
    public float detectionRange = 5f;
    public bool ChestOpened = false;
    private bool playerInRange = false;
    private playerMovement playerController;
    [SerializeField] private string chestOpenPrompt = " Press E: Chest";
    private string currentPrompt = null;
    private GUIStyle promptStyle;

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
        playerController = null;

        foreach (Collider collider in playersInRange)
        {
            if (collider.CompareTag("Player"))
            {
                playerInRange = true;
                playerController = collider.GetComponentInParent<playerMovement>();
                break;
            }
        }

        bool hasKey = playerController != null && playerController.IsKeyCollected();
        currentPrompt = playerInRange && !ChestOpened && hasKey ? chestOpenPrompt : null;

        // If player is in range and presses E, open the chest.
        if (!ChestOpened && playerInRange && hasKey && Input.GetKeyDown(KeyCode.E))
        {
            openChest();
        }
    }

    private void OnGUI()
    {
        if (string.IsNullOrEmpty(currentPrompt))
        {
            return;
        }

        if (promptStyle == null)
        {
            promptStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = 24
            };
            promptStyle.normal.textColor = Color.white;
        }

        GUI.Label(new Rect(0f, Screen.height - 100f, Screen.width, 40f), currentPrompt, promptStyle);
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
                    