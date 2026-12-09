using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Dialogue : MonoBehaviour
{
    [Header("Dialogue UI")]
    [SerializeField] private Canvas dialogueCanvas;
    [SerializeField] private TMP_Text dialogueText;

    [Header("Dialogue Text by Interaction")]
    [TextArea(2, 5)]
    [SerializeField] private string keyDialogueText = "I found the key. This will probably open something.";
    [TextArea(2, 5)]
    [SerializeField] private string batteryDialogueText = "This battery might restore power to the puzzle.";
    [TextArea(2, 5)]
    [SerializeField] private string doorCodeDialogueText = "This door code could unlock the keypad.";

    [Header("Detection")]
    [SerializeField] private float detectionRange = 5f;
    [SerializeField] private Transform playerTransform;

    [Header("Puzzle UI to Hide Dialogue During")]
    [SerializeField] private Canvas simonSaysCanvas;
    [SerializeField] private Canvas keypadCanvas;
    [SerializeField] private Canvas doorCodeCanvas;

    private playerMovement playerController;
    private readonly Collider[] interactionResults = new Collider[32];
    private string currentDialogueTag;

    private void Awake()
    {
        if (dialogueCanvas == null)
        {
            dialogueCanvas = GetComponentInChildren<Canvas>(true);
        }

        if (dialogueText == null && dialogueCanvas != null)
        {
            dialogueText = dialogueCanvas.GetComponentInChildren<TMP_Text>(true);
        }

        HideDialogue();
    }

    private void OnEnable()
    {
        playerMovement.InteractableDialogueCompleted += HideDialogueForObject;
    }

    private void OnDisable()
    {
        playerMovement.InteractableDialogueCompleted -= HideDialogueForObject;
    }

    private void Start()
    {
        playerController = FindAnyObjectByType<playerMovement>();

        if (playerTransform == null && playerController != null)
        {
            playerTransform = playerController.transform;
        }

        if (playerTransform == null)
        {
            GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
            if (playerObject != null)
            {
                playerTransform = playerObject.transform;
            }
        }
    }

    private void Update()
    {
        if (IsPuzzleUIActive())
        {
            HideDialogue();
            return;
        }

        if (playerTransform == null || playerController == null)
        {
            playerController = FindAnyObjectByType<playerMovement>();
            if (playerController != null)
            {
                playerTransform = playerController.transform;
            }
            return;
        }

        int objectCount = Physics.OverlapSphereNonAlloc(
            playerTransform.position,
            detectionRange,
            interactionResults);

        for (int i = 0; i < objectCount; i++)
        {
            Collider collider = interactionResults[i];

            if (collider == null)
            {
                continue;
            }

            if (collider.CompareTag("Key") && !playerController.IsKeyCollected())
            {
                ShowDialogue("Key", keyDialogueText);
                return;
            }

            if (collider.CompareTag("Battery") && !BatteryEnabled.isBatteryCollected)
            {
                ShowDialogue("Battery", batteryDialogueText);
                return;
            }

            if (collider.CompareTag("DoorCode")
                && !playerController.IsDoorCodeCollected()
                && playerController.IsCodeRevealed())
            {
                MemoryBox memoryBox = FindAnyObjectByType<MemoryBox>();
                if (memoryBox != null && memoryBox.IsMemoryBoxInteracted())
                {
                    ShowDialogue("DoorCode", doorCodeDialogueText);
                    return;
                }
            }
        }

        HideDialogue();
    }

    private bool IsPuzzleUIActive()
    {
        return IsCanvasActive(simonSaysCanvas)
            || IsCanvasActive(keypadCanvas)
            || IsCanvasActive(doorCodeCanvas);
    }

    private static bool IsCanvasActive(Canvas canvas)
    {
        return canvas != null && canvas.gameObject.activeInHierarchy;
    }

    private void ShowDialogue(string objectTag, string text)
    {
        if (string.IsNullOrEmpty(text))
        {
            HideDialogue();
            return;
        }

        currentDialogueTag = objectTag;

        if (dialogueCanvas != null)
        {
            dialogueCanvas.gameObject.SetActive(true);
            dialogueCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            dialogueCanvas.sortingOrder = 100;
        }

        if (dialogueText != null)
        {
            dialogueText.gameObject.SetActive(true);
            dialogueText.text = text;
        }
    }

    private void HideDialogueForObject(string objectTag)
    {
        if (string.Equals(currentDialogueTag, objectTag, StringComparison.OrdinalIgnoreCase))
        {
            HideDialogue();
        }
    }

    private void HideDialogue()
    {
        currentDialogueTag = null;

        if (dialogueText != null)
        {
            dialogueText.gameObject.SetActive(false);
        }

        if (dialogueCanvas != null)
        {
            dialogueCanvas.gameObject.SetActive(false);
        }
    }

    public void RefreshDialogue()
    {
        enabled = true;
    }
}
