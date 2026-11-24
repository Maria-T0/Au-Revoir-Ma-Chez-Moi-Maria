using UnityEngine;
using UnityEngine.UI;

public class DoorCodeUI : MonoBehaviour
{
    [SerializeField] private Canvas doorCodeCanvas;
    [SerializeField] private Image doorCodeImage;
    [SerializeField] private Button exitButton;

    private playerMovement playerController;

    // Hide the door-code canvas until the player has collected the code.
    private void Awake()
    {
        playerController = FindAnyObjectByType<playerMovement>();
        playerMovement.DoorCodeCollected += ShowDoorCode;

        if (exitButton != null)
        {
            exitButton.onClick.AddListener(ExitDoorCode);
        }

        if (doorCodeCanvas == null)
        {
            doorCodeCanvas = GetComponent<Canvas>();
        }

        if (doorCodeCanvas != null)
        {
            doorCodeCanvas.gameObject.SetActive(false);
        }
        else
        {
            gameObject.SetActive(false);
        }
    }

    private void OnDestroy()
    {
        playerMovement.DoorCodeCollected -= ShowDoorCode;

        if (exitButton != null)
        {
            exitButton.onClick.RemoveListener(ExitDoorCode);
        }
    }

    // Called by PlayerMovement after the door-code object is collected.
    public void ShowDoorCode()
    {
        if (playerController == null)
        {
            playerController = FindAnyObjectByType<playerMovement>();
        }

        if (playerController != null)
        {
            playerController.SetMovementLocked(true);
        }

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (doorCodeCanvas != null)
        {
            doorCodeCanvas.gameObject.SetActive(true);
        }
        else
        {
            gameObject.SetActive(true);
        }

        if (doorCodeImage != null)
        {
            doorCodeImage.enabled = true;
        }
    }

    // Connect the UI Exit button to this method in the Inspector.
    public void ExitDoorCode()
    {
        if (playerController != null)
        {
            playerController.SetMovementLocked(false);
        }

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        if (doorCodeCanvas != null)
        {
            Destroy(doorCodeCanvas.gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
}
