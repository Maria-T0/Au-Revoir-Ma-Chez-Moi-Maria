using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI; 


public class KeyPad : MonoBehaviour
{
    [SerializeField] private AudioSource keypadAudioSource;
    [SerializeField] private AudioSource keypadFailureAudioSource;
    [SerializeField] private string correctCode = "1111"; 
    [SerializeField] private Text codeDisplay;
    [SerializeField] private Button[] digitButtons;
    [SerializeField] private Canvas keypadCanvas;
    [SerializeField] private GameObject doorToDestroy;
    [SerializeField] private float detectionRange = 5f;
    [SerializeField] private string keypadPrompt = "Press E: Use Keypad";
    [SerializeField] private Transform playerCamera;

    private string enteredCode = "";
    private playerMovement playerController;
    private bool keypadOpen;
    private bool showPrompt;
    private GUIStyle promptStyle;

    private void Awake()
    {
        if (keypadAudioSource == null)
        {
            keypadAudioSource = GetComponent<AudioSource>();
        }

        if (keypadCanvas == null)
        {
            keypadCanvas = GetComponent<Canvas>();
        }

        if (keypadCanvas != null)
        {
            keypadCanvas.gameObject.SetActive(false);
        }

        playerController = FindAnyObjectByType<playerMovement>();

        for (int i = 0; i < digitButtons.Length; i++)
        {
            if (digitButtons[i] == null)
            {
                continue;
            }

            int digit = i;
            digitButtons[i].onClick.AddListener(() => AddDigit(digit.ToString()));
        }

        UpdateDisplay();
    }

    private void Start()
    {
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

    private void Update()
    {
        if (keypadOpen)
        {
            showPrompt = false;

            if (Input.GetKeyDown(KeyCode.Escape))
            {
                CloseKeypad();
            }

            return;
        }

        showPrompt = IsPlayerLookingAtKeypad();

        if (showPrompt && Input.GetKeyDown(KeyCode.E))
        {
            OpenKeypad();
        }
    }

    private bool IsPlayerLookingAtKeypad()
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

    private void OnDestroy()
    {
        for (int i = 0; i < digitButtons.Length; i++)
        {
            if (digitButtons[i] != null)
            {
                digitButtons[i].onClick.RemoveAllListeners();
            }
        }
    }

    public void AddDigit(string digit)
    {
        if (enteredCode.Length >= correctCode.Length)
        {
            return;
        }

        if (!string.IsNullOrEmpty(digit) && digit.Length == 1 && char.IsDigit(digit[0]))
        {
            enteredCode += digit;
            UpdateDisplay();

            if (enteredCode.Length == correctCode.Length)
            {
                SubmitCode();
            }
        }
    }

    public void ClearCode()
    {
        enteredCode = "";
        UpdateDisplay();
    }

    private void SubmitCode()
    {
        if (enteredCode == correctCode)
        {
            if (keypadAudioSource != null)
            {
                keypadAudioSource.Play();
            }

            if (doorToDestroy != null)
            {
                doorToDestroy.SetActive(false);
            }

            CloseKeypad();
        }
        else
        {
            if (keypadFailureAudioSource != null)
            {
                keypadFailureAudioSource.Play();
            }

            ClearCode();
        }
    }

    private void UpdateDisplay()
    {
        if (codeDisplay != null)
        {
            codeDisplay.text = enteredCode;
        }
    }

    public void OpenKeypad()
    {
        ClearCode();

        if (keypadCanvas != null)
        {
            keypadCanvas.gameObject.SetActive(true);
        }

        keypadOpen = true;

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
    }

    public void CloseKeypad()
    {
        keypadOpen = false;
        showPrompt = false;

        if (playerController != null)
        {
            playerController.SetMovementLocked(false);
        }

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        if (keypadCanvas != null)
        {
            keypadCanvas.gameObject.SetActive(false);
        }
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

        GUI.Label(new Rect(0f, Screen.height - 100f, Screen.width, 40f), keypadPrompt, promptStyle);
    }
}
