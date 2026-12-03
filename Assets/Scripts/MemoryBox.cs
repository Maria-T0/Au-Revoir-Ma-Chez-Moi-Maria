using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MemoryBox : MonoBehaviour
{
    // Opens the Simon Says puzzle after the player has collected the required items.
    [SerializeField] private GameObject doorCode;
    [SerializeField] private GameObject simonCanvas;
    [SerializeField] private float detectionRange = 5f;
    [SerializeField] private string memoryBoxPrompt = "Press E: Memory Box";
    [SerializeField] private string cannotInteractPrompt = "Cannot interact - collect the Battery and Key";
    [SerializeField] private Transform playerCamera;
    [SerializeField] private AudioSource interactionSound;

    private playerMovement playerMovement;
    private bool memoryBoxInteracted = false;
    private bool showPrompt = false;
    private GUIStyle promptStyle;


    void Awake()
    {
        // Keep the door code and Simon UI hidden until their requirements are met.
        if (doorCode != null)
        {
            doorCode.SetActive(false);
        }

        if (simonCanvas != null)
        {
            simonCanvas.SetActive(false);
        }
    }

    void Start()
    {
        if (doorCode != null)
        {
            doorCode.SetActive(false);
        }

        if (simonCanvas != null)
        {
            simonCanvas.SetActive(false);
        }

        playerMovement = FindAnyObjectByType<playerMovement>();

        if (playerCamera == null)
        {
            Camera camera = Camera.main;
            if (camera != null)
            {
                playerCamera = camera.transform;
            }
        }

        promptStyle = null;
    }

    void Update()
    {
        showPrompt = CanShowPrompt();

        if (showPrompt && Input.GetKeyDown(KeyCode.E))
        {
            Debug.Log("MemoryBox: E pressed; checking interaction requirements.", this);
            TryRevealDoorCode();
        }
    }

    private bool IsPlayerLookingAtMemoryBox()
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

    private void TryRevealDoorCode()
    {
        // Verify distance, battery, key, and one-time interaction requirements.
        if (playerMovement == null)
        {
            Debug.LogWarning("MemoryBox: PlayerMovement reference is missing.", this);
            return;
        }

        if (!IsPlayerLookingAtMemoryBox())
        {
            Debug.Log("MemoryBox: Player is not looking at the box.", this);
            return;
        }

        if (memoryBoxInteracted)
        {
            Debug.Log("MemoryBox: Already interacted with.", this);
            return;
        }

        if (!BatteryEnabled.isBatteryCollected)
        {
            Debug.Log("MemoryBox: Interaction blocked because the battery has not been collected.", this);
            return;
        }

        if (!playerMovement.IsKeyCollected())
        {
            Debug.Log("MemoryBox: Interaction blocked because the key has not been collected.", this);
            return;
        }

        Debug.Log("MemoryBox: Requirements met; revealing the door code.", this);
        RevealDoorCode();
    }

    private void RevealDoorCode()
    {
        // Lock the player, show the Simon UI, and start its delayed preview.
        memoryBoxInteracted = true;
        showPrompt = false;
        playerMovement.SetMovementLocked(true);

        if (simonCanvas != null)
        {
            simonCanvas.SetActive(true);

            SimonSaysGame simonSaysGame = FindAnyObjectByType<SimonSaysGame>();
            if (simonSaysGame != null)
            {
                simonSaysGame.BeginAfterDelay();
            }
        }

        InteractionAudio.Play(interactionSound, transform.position);
    }

    public void CompleteSimonSays()
    {
        // Reveal and enable the door code after all Simon Says rounds are complete.
        if (doorCode != null)
        {
            doorCode.SetActive(true);
        }

        if (playerMovement != null)
        {
            playerMovement.SetCodeRevealed(true);
        }
    }

    public bool IsMemoryBoxInteracted()
    {
        return memoryBoxInteracted;
    }

    private bool CanShowPrompt()
    {
        return !memoryBoxInteracted && IsPlayerLookingAtMemoryBox();
    }

    public bool CanShowPrompt(Vector3 playerPosition)
    {
        float distance = Vector3.Distance(transform.position, playerPosition);
        return !memoryBoxInteracted && distance <= detectionRange && IsPlayerLookingAtMemoryBox();
    }

    public string GetPrompt()
    {
        if (!BatteryEnabled.isBatteryCollected)
        {
            return "Cannot interact - collect the Battery";
        }

        if (playerMovement != null && !playerMovement.IsKeyCollected())
        {
            return "Cannot interact - collect the Key";
        }

        return memoryBoxPrompt;
    }

    public string CannotInteractPrompt
    {
        get { return cannotInteractPrompt; }
    }

    private void OnGUI()
    {
        if (!showPrompt)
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

        GUI.Label(new Rect(0f, Screen.height - 100f, Screen.width, 40f), GetPrompt(), promptStyle);
    }
}
