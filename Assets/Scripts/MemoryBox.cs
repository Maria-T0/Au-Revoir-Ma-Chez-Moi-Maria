using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MemoryBox : MonoBehaviour
{
    [SerializeField] private GameObject doorCode;
    [SerializeField] private float detectionRange = 2f;
    [SerializeField] private string memoryBoxPrompt = " Press E: Memory Box";
    private playerMovement playerMovement;
    private bool memoryBoxInteracted = false;


    void Awake()
    {
        if (doorCode != null)
        {
            doorCode.SetActive(false);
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
            TryRevealDoorCode();
        }
    }

    private void TryRevealDoorCode()
    {
        if (playerMovement == null)
            return;

        float distanceToPlayer = Vector3.Distance(transform.position, playerMovement.transform.position);
        
        if (distanceToPlayer > detectionRange)
            return;

        if (memoryBoxInteracted)
            return;

        if (!BatteryEnabled.isBatteryCollected)
            return;

        if (!playerMovement.IsKeyCollected())
            return;

        RevealDoorCode();
    }

    private void RevealDoorCode()
    {
        if (doorCode != null)
        {
            doorCode.SetActive(true);
            memoryBoxInteracted = true;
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
