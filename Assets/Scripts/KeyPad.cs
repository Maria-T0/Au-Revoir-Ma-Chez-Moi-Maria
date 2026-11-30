using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;
using TMPro;


public class KeyPad : MonoBehaviour
{
    [SerializeField] private AudioSource keypadAudioSource;
    [SerializeField] private AudioSource keypadFailureAudioSource;
    [SerializeField] private string correctCode = "1111"; 
    [SerializeField] private TMP_Text codeDisplay;
    [SerializeField] private Button[] digitButtons;
    [SerializeField] private GameObject keypadUI;
    [SerializeField] private GameObject keypadObject;
    [SerializeField] private KeyCode interactionKey = KeyCode.E;
    [SerializeField] private GameObject doorToDestroy;
    [SerializeField] private float detectionRange = 5f;
    [SerializeField] private string keypadPrompt = "Press E: Use Keypad";
    [SerializeField] private Transform playerCamera;

    private string enteredCode = "";
    private playerMovement playerController;
    private bool keypadOpen;
    private bool keypadSolved;
    private bool showPrompt;
    private GUIStyle promptStyle;

    private void Awake()
    {
        if (keypadAudioSource == null)
        {
            keypadAudioSource = GetComponent<AudioSource>();
        }

        if (keypadUI == null)
        {
            Canvas canvas = GetComponentInChildren<Canvas>(true);
            if (canvas != null)
            {
                keypadUI = canvas.gameObject;
            }
        }

        if (keypadObject == null)
        {
            keypadObject = gameObject;
        }

        if (keypadUI != null)
        {
            keypadUI.SetActive(false);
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

        keypadPrompt = "Press " + interactionKey.ToString() + ": Use Keypad";
    }

    private void Update()
    {
        if (keypadSolved)
        {
            showPrompt = false;
            return;
        }

        if (keypadOpen)
        {
            showPrompt = false;

            if (Input.GetKeyDown(KeyCode.Escape))
            {
                CloseKeypad();
            }

            return;
        }

        if (playerController == null)
        {
            playerController = FindAnyObjectByType<playerMovement>();
        }

        bool isLookingAtKeypad = IsPlayerLookingAtKeypad();

        if (isLookingAtKeypad)
        {
            if (playerController != null && playerController.IsDoorCodeCollected())
            {
                keypadPrompt = "Press " + interactionKey.ToString() + ": Use Keypad";
                showPrompt = true;

                if (Input.GetKeyDown(interactionKey))
                {
                    OpenKeypad();
                }
            }
            else
            {
                keypadPrompt = "Keypad currently not interactable";
                showPrompt = true;
            }
        }
        else
        {
            showPrompt = false;
        }
    }

    private bool IsPlayerLookingAtKeypad()
    {
        if (keypadObject == null)
        {
            return false;
        }

        if (playerCamera == null)
        {
            return false;
        }

        Transform keypadTransform = keypadObject.transform;

        RaycastHit hit;
        if (Physics.Raycast(playerCamera.position, playerCamera.forward, out hit, detectionRange))
        {
            Transform hitTransform = hit.collider.transform;
            if (hitTransform == keypadTransform || hitTransform.IsChildOf(keypadTransform) || keypadTransform.IsChildOf(hitTransform))
            {
                return true;
            }
        }

        float distance = Vector3.Distance(playerCamera.position, keypadTransform.position);
        if (distance <= detectionRange)
        {
            Vector3 direction = (keypadTransform.position - playerCamera.position).normalized;
            float dot = Vector3.Dot(playerCamera.forward, direction);
            return dot >= 0.85f;
        }

        return false;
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
        if (keypadSolved)
        {
            return;
        }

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
            keypadSolved = true;

            if (keypadAudioSource != null)
            {
                keypadAudioSource.Play();
            }

            if (playerController != null)
            {
                playerController.SetCodeRevealed(true);
            }

            CloseKeypad();

            if (doorToDestroy != null)
            {
                Destroy(doorToDestroy);
            }

            if (keypadObject != null)
            {
                Destroy(keypadObject);
            }
            else
            {
                Destroy(gameObject);
            }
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
        if (keypadSolved || keypadOpen)
        {
            return;
        }

        ClearCode();

        if (keypadUI != null)
        {
            keypadUI.SetActive(true);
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

        if (keypadUI != null)
        {
            keypadUI.SetActive(false);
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
