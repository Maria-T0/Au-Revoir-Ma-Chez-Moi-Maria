using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MemoryBox : MonoBehaviour
{
    [SerializeField] private GameObject doorCode;
    [SerializeField] private float detectionRange = 5f;
    private playerMovement playerMovement;
    private bool memoryBoxInteracted = false;

    void Start()
    {
        playerMovement = FindObjectOfType<playerMovement>();
        
        if (doorCode != null)
        {
            doorCode.SetActive(false);
        }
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
}
