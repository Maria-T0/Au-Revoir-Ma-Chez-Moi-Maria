using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MemoryBox : MonoBehaviour
{
    // Opens the Simon Says puzzle after the player has collected the required items.
    [SerializeField] private GameObject doorCode;
    [SerializeField] private GameObject simonCanvas;
    [SerializeField] private float detectionRange = 2f;
    [SerializeField] private string memoryBoxPrompt = " Press E: Memory Box";
    [SerializeField] private AudioSource interactionSound;
    private playerMovement playerMovement;
    private bool memoryBoxInteracted = false;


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
        playerMovement = FindAnyObjectByType<playerMovement>();
    }

    void Update()
    {
        // Listen for the interaction key and check whether the player is close enough.
        if (Input.GetKeyDown(KeyCode.E))
        {
            Debug.Log("MemoryBox: E pressed; checking interaction requirements.", this);
            TryRevealDoorCode();
        }
    }

    private void TryRevealDoorCode()
    {
        // Verify distance, battery, key, and one-time interaction requirements.
        if (playerMovement == null)
        {
            Debug.LogWarning("MemoryBox: PlayerMovement reference is missing.", this);
            return;
        }

        float distanceToPlayer = Vector3.Distance(transform.position, playerMovement.transform.position);
        
        if (distanceToPlayer > detectionRange)
        {
            Debug.Log($"MemoryBox: Player is too far away ({distanceToPlayer:F2}).", this);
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

    public bool CanShowPrompt(Vector3 playerPosition)
    {
        return !memoryBoxInteracted &&
            BatteryEnabled.isBatteryCollected &&
            Vector3.Distance(transform.position, playerPosition) <= detectionRange;
    }

    public string GetPrompt()
    {
        return memoryBoxPrompt;
    }
}
