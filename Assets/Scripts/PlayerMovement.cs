using System.Collections;
using System;
using System.Collections.Generic;   
using UnityEngine;

public class playerMovement : MonoBehaviour
{
    // Handles first-person movement, camera look, and nearby item interactions.
    public float speed = 5f; 
    public Transform playerCamera;
    public float mouseSensitivity = 100f;
    public float verticalClamp = 80f;
    public bool invertY = false;
    public Rigidbody playerRigidbody;
    public float raycastDistance = 5f;
    public GameObject doorToDestroy;
    [SerializeField] private float promptRefreshInterval = 0.1f;

    [SerializeField] private string keyPrompt = "Collect Key (C)";
    [SerializeField] private string batteryPrompt = "Collect Battery (C)";
    [SerializeField] private string doorCodePrompt = "Collect Door Code (C)";
    [SerializeField] private string doorPrompt = "Use Code (E)";
    [SerializeField] private string escapedPrompt = "You escaped";
    [SerializeField] private AudioSource Key_PickupSound;
    [SerializeField] private AudioSource doorCodePickupSound;
    [SerializeField] private AudioSource doorOpenSound;
    public static event Action DoorCodeCollected;
    public static event Action<string> InteractableDialogueCompleted;

    private float horizontalInput;
    private float verticalInput;
    private float pendingMouseXInput;
    private float mouseYInput;
    private float xRotation = 0f;
    private bool keyCollected = false;
    private bool codeFound = false;
    private bool codeRevealed = false;
    private bool doorOpened = false;
    private bool movementLocked = false;
    private MemoryBox memoryBox;
    private string currentPrompt = "";
    private GUIStyle promptStyle;
    private float nextPromptRefresh;
    private readonly Collider[] interactionResults = new Collider[32];

    void Start()
    {
        // Find missing component references and initialize the player cursor state.
        if (playerCamera == null)
        {
            Camera cam = GetComponentInChildren<Camera>();
            if (cam != null)
            {
                playerCamera = cam.transform;
            }
        }

        if (playerRigidbody == null)
        {
            playerRigidbody = GetComponent<Rigidbody>();
        }

        if (playerRigidbody != null && playerRigidbody.interpolation == RigidbodyInterpolation.None)
        {
            playerRigidbody.interpolation = RigidbodyInterpolation.Interpolate;
        }

        memoryBox = FindAnyObjectByType<MemoryBox>();

        SetMovementLocked(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        // Read movement input, refresh prompts, and process collectible interactions.
        if (movementLocked)
        {
            horizontalInput = 0f;
            verticalInput = 0f;
            pendingMouseXInput = 0f;
            mouseYInput = 0f;
        }
        else
        {
            horizontalInput = Input.GetAxis("Horizontal");
            verticalInput = Input.GetAxis("Vertical");

            if (Math.Abs(horizontalInput) < 0.01f)
            {
                horizontalInput = (Input.GetKey(KeyCode.D) ? 1f : 0f)
                    - (Input.GetKey(KeyCode.A) ? 1f : 0f);
            }

            if (Math.Abs(verticalInput) < 0.01f)
            {
                verticalInput = (Input.GetKey(KeyCode.W) ? 1f : 0f)
                    - (Input.GetKey(KeyCode.S) ? 1f : 0f);
            }

            pendingMouseXInput += Input.GetAxis("Mouse X") * mouseSensitivity;
            mouseYInput = Input.GetAxis("Mouse Y") * mouseSensitivity;
            if (invertY) mouseYInput = -mouseYInput;
        }

        if (Time.unscaledTime >= nextPromptRefresh)
        {
            nextPromptRefresh = Time.unscaledTime + promptRefreshInterval;
            UpdateInteractionPrompt();
        }

        CollectItems();
    }

    void FixedUpdate()
    {
        // Apply movement through the physics system.
        MovePlayer();
    }

    void LateUpdate()
    {
        // Apply camera rotation after the player movement update.
        playerLook();
    }

    private void MovePlayer()
    {
        // Stop movement while a puzzle is active; otherwise move the player normally.
        if (movementLocked)
        {
            return;
        }

        if (playerRigidbody != null)
        {
            Vector3 localMove = new Vector3(horizontalInput, 0f, verticalInput);
            if (localMove.sqrMagnitude > 1f)
            {
                localMove.Normalize();
            }

            Vector3 worldMove = transform.TransformDirection(localMove) * speed * Time.fixedDeltaTime;
            Vector3 newPosition = playerRigidbody.position + worldMove;
            playerRigidbody.MovePosition(newPosition);

            if (pendingMouseXInput != 0f)
            {
                playerRigidbody.MoveRotation(playerRigidbody.rotation * Quaternion.Euler(0f, pendingMouseXInput, 0f));
                pendingMouseXInput = 0f;
            }
        }
        else
        {
            transform.Translate(Vector3.forward * Time.deltaTime * speed * verticalInput);
            transform.Translate(Vector3.right * Time.deltaTime * speed * horizontalInput);
        }
    }

    private void playerLook()
    {
        if (movementLocked)
        {
            return;
        }

        xRotation -= mouseYInput;
        xRotation = Mathf.Clamp(xRotation, -verticalClamp, verticalClamp);

        if (playerCamera != null)
        {
            playerCamera.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        }

    }

    public bool IsKeyCollected()
    {
        return keyCollected;
    }

    public bool IsDoorCodeCollected()
    {
        return codeFound;
    }

    public bool IsCodeRevealed()
    {
        return codeRevealed;
    }

    public void SetCodeRevealed(bool revealed)
    {
        codeRevealed = revealed;
    }

    public void SetMovementLocked(bool locked)
    {
        // Enable or disable movement and clear existing velocity when locking the player.
        movementLocked = locked;
        horizontalInput = 0f;
        verticalInput = 0f;
        pendingMouseXInput = 0f;

        if (locked && playerRigidbody != null)
        {
            playerRigidbody.linearVelocity = Vector3.zero;
            playerRigidbody.angularVelocity = Vector3.zero;
        }
    }

    private void CollectItems() 
    {
        // Detect nearby tagged objects and collect them using their interaction keys.
        bool doorInteractionKeyPressed = Input.GetKeyDown(KeyCode.E);
        bool collectKeyPressed = Input.GetKeyDown(KeyCode.C);

        if (doorInteractionKeyPressed || collectKeyPressed)
        {
            int objectCount = Physics.OverlapSphereNonAlloc(transform.position, raycastDistance, interactionResults);
            
            for (int i = 0; i < objectCount; i++)
            {
                Collider collider = interactionResults[i];
                if (collider.CompareTag("Key") && collectKeyPressed)
                {
                    keyCollected = true;
                    InteractionAudio.Play(Key_PickupSound, collider.transform.position, collider.transform);
                    Destroy(collider.gameObject);
                    InteractableDialogueCompleted?.Invoke("Key");
                }
                else if (collider.CompareTag("Battery") && collectKeyPressed)
                {
                    BatteryEnabled battery = collider.GetComponent<BatteryEnabled>();
                    if (battery != null && battery.IsPlayerInRange(transform.position))
                    {
                        battery.CollectBattery();
                        InteractableDialogueCompleted?.Invoke("Battery");
                        Debug.Log("playerMovement: Battery collected by player.", this);
                    }
                }
                else if (collider.CompareTag("DoorCode") && collectKeyPressed)
                {
                    if (codeRevealed && collider.gameObject.activeSelf && memoryBox != null && memoryBox.IsMemoryBoxInteracted())
                    {
                        codeFound = true;
                        InteractionAudio.Play(doorCodePickupSound, collider.transform.position, collider.transform);
                        Destroy(collider.gameObject);
                        DoorCodeCollected?.Invoke();
                        InteractableDialogueCompleted?.Invoke("DoorCode");
                    }
                }
            }
        }
    }

    private void UpdateInteractionPrompt()
    {
        // Choose the correct on-screen prompt for the nearest available interaction.
        currentPrompt = "";

        if (doorOpened)
        {
            currentPrompt = escapedPrompt;
            return;
        }

        int objectCount = Physics.OverlapSphereNonAlloc(transform.position, raycastDistance, interactionResults);

        for (int i = 0; i < objectCount; i++)
        {
            Collider collider = interactionResults[i];
            if (collider.CompareTag("Key") && !keyCollected)
            {
                currentPrompt = keyPrompt;
                return;
            }

            if (collider.CompareTag("Battery"))
            {
                BatteryEnabled battery = collider.GetComponent<BatteryEnabled>();
                if (battery != null && battery.IsPlayerInRange(transform.position))
                {
                    currentPrompt = batteryPrompt;
                    return;
                }
            }

            if (collider.CompareTag("DoorCode") && codeRevealed && memoryBox != null && memoryBox.IsMemoryBoxInteracted())
            {
                currentPrompt = doorCodePrompt;
                return;
            }
        }
    }

    private void OnGUI()
    {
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

    private void ResetMovementAndCursor()
    {
        // Explicitly reset player movement and cursor state.
        SetMovementLocked(false);
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}

//private void functionName(){
//  if(hasObject == true){
//      interact as normal
//  }
//  else if(hasObject == false){
//      display hint dialogue
//  }
//}//}