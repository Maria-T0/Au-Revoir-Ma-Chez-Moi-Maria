using UnityEngine;
using UnityEngine;

public class Chest_Open : MonoBehaviour
{
    // Opens the chest when the player is nearby and has collected the key.
    public Transform chestLid;
    public GameObject battery;
    public float detectionRange = 5f;
    public bool ChestOpened = false;
    [SerializeField] private Transform playerCamera;
    [SerializeField] private string cannotOpenPrompt = "Cannot open - collect the Key";
    [SerializeField] private string chestOpenPrompt = " Press E: Chest";
    [SerializeField] private AudioSource openSound;
    private bool playerInRange = false;
    private playerMovement playerController;
    private string currentPrompt = null;
    private GUIStyle promptStyle;

    void Start()
    {
        playerController = FindAnyObjectByType<playerMovement>();

        if (playerCamera == null)
        {
            Camera camera = Camera.main;
            if (camera != null)
            {
                playerCamera = camera.transform;
            }
        }

        // Hide the battery until the chest has been opened.
        if (battery != null)
        {
            battery.SetActive(false);
            Debug.Log("Chest_Open: Battery found and hidden until the chest opens.", this);
        }
        else
        {
            Debug.LogWarning("Chest_Open: No battery is assigned in the Inspector.", this);
        }
    }

    void Update()
    {
        // Raycast through the player's camera to detect the chest.
        playerInRange = IsPlayerLookingAtChest();

        if (!ChestOpened && playerInRange)
        {
            bool hasKey = playerController != null && playerController.IsKeyCollected();
            currentPrompt = hasKey ? chestOpenPrompt : cannotOpenPrompt;

            if (hasKey && Input.GetKeyDown(KeyCode.E))
            {
                Debug.Log("Chest_Open: E pressed; opening chest.", this);
                openChest();
            }
        }
        else
        {
            currentPrompt = null;
        }
    }

    private bool IsPlayerLookingAtChest()
    {
        if (playerCamera == null)
        {
            return false;
        }

        RaycastHit hit;
        if (!Physics.Raycast(playerCamera.position, playerCamera.forward, out hit, detectionRange))
        {
            return false;
        }

        Transform hitTransform = hit.collider.transform;
        return hitTransform == transform || hitTransform.IsChildOf(transform) || transform.IsChildOf(hitTransform);
    }

    private void OnGUI()
    {
        // Draw the chest interaction prompt when the player can open it.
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
        // Detach and reveal the battery, then remove the chest lid.
        ChestOpened = true;
        InteractionAudio.Play(openSound, transform.position, chestLid);

        // Detach the battery before destroying the lid so it is not destroyed with it.
        if (battery != null)
        {
            battery.transform.SetParent(null, true);
            Debug.Log("Chest_Open: Battery detached from the chest lid.", this);
        }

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