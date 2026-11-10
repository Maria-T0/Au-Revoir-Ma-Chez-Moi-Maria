using System.Collections;
using System.Collections.Generic;   
using UnityEngine;

public class playerMovement : MonoBehaviour
{
    public float speed = 0f; 
    public Transform playerCamera;
    public float mouseSensitivity = 100f;
    public float verticalClamp = 80f;
    public bool invertY = false;
    public Rigidbody playerRigidbody;
    public float raycastDistance = 5f;
    public GameObject doorToDestroy;

    private float horizontalInput;
    private float verticalInput;
    private float xRotation = 0f;
    private bool keyCollected = false;
    private bool codeFound = false;
    private bool codeRevealed = false;
    private MemoryBox memoryBox;

    void Start()
    {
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

        memoryBox = FindObjectOfType<MemoryBox>();

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        horizontalInput = Input.GetAxis("Horizontal");
        verticalInput = Input.GetAxis("Vertical");
        collectItems();
    }

    void FixedUpdate()
    {
        MovePlayer();
    }

    void LateUpdate()
    {
        playerLook();
    }

    private void MovePlayer()
    {
        if (playerRigidbody != null)
        {
            Vector3 localMove = new Vector3(horizontalInput, 0f, verticalInput);
            Vector3 worldMove = transform.TransformDirection(localMove) * speed * Time.fixedDeltaTime;
            Vector3 newPosition = playerRigidbody.position + worldMove;
            playerRigidbody.MovePosition(newPosition);
        }
        else
        {
            transform.Translate(Vector3.forward * Time.deltaTime * speed * verticalInput);
            transform.Translate(Vector3.right * Time.deltaTime * speed * horizontalInput);
        }
    }

    private void playerLook()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;
        if (invertY) mouseY = -mouseY;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -verticalClamp, verticalClamp);

        if (playerCamera != null)
        {
            playerCamera.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        }

        transform.Rotate(Vector3.up * mouseX);
    }

    public bool IsKeyCollected()
    {
        return keyCollected;
    }

    public void SetCodeRevealed(bool revealed)
    {
        codeRevealed = revealed;
    }

    private void collectItems() 
    {
        if (Input.GetKeyDown(KeyCode.E)) 
        {
            Collider[] objectsInRange = Physics.OverlapSphere(transform.position, raycastDistance);
            
            foreach (Collider collider in objectsInRange)
            {
                if (collider.CompareTag("Key"))
                {
                    keyCollected = true;
                    Destroy(collider.gameObject);
                }
                else if (collider.CompareTag("Battery"))
                {
                    BatteryEnabled battery = collider.GetComponent<BatteryEnabled>();
                    if (battery != null && battery.IsPlayerInRange(transform.position))
                    {
                        battery.CollectBattery();
                    }
                }
                else if (collider.CompareTag("DoorCode"))
                {
                    if (codeRevealed && collider.gameObject.activeSelf && memoryBox.IsMemoryBoxInteracted())
                    {
                        codeFound = true;
                        Destroy(collider.gameObject);
                    }
                }
                else if (collider.CompareTag("Door"))
                {
                    if (codeFound && collider.gameObject == doorToDestroy)
                    {
                        Destroy(doorToDestroy);
                    }
                }
            }
        }
    }
}