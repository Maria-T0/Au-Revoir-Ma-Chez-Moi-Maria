using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MemoryBox : MonoBehaviour
{
    [SerializeField] private GameObject doorCode;
    [SerializeField] private GameObject simonCanvas;
    [SerializeField] private float detectionRange = 2f;
    [SerializeField] private string memoryBoxPrompt = " Press E: Memory Box";
    [SerializeField] private AudioSource interactionSound;
    private playerMovement playerMovement;
    private bool memoryBoxInteracted = false;


    void Awake()
    {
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
        if (Input.GetKeyDown(KeyCode.E))
        {
            Debug.Log("MemoryBox: E pressed; checking interaction requirements.", this);
            TryRevealDoorCode();
        }
    }

    private void TryRevealDoorCode()
    {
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
