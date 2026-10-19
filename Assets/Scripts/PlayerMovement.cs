using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class playerMovement : MonoBehaviour
{
    public float speed = 0f;
    public Rigidbody playerRigidbody;
    [SerializeField] private Transform cameraTransform;

    private float horizontalInput;
    private float verticalInput;

    void Start()
    {

        if (playerRigidbody == null)
        {
            playerRigidbody = GetComponent<Rigidbody>();
        }

        if (cameraTransform == null && Camera.main != null)
        {
            cameraTransform = Camera.main.transform;
        }
    }

    void Update()
    {
        // Read inputs in Update for responsiveness.
        horizontalInput = Input.GetAxis("Horizontal");
        verticalInput = Input.GetAxis("Vertical");
    }

    void FixedUpdate()
    {
        // Movement using Rigidbody to respect physics.
        Transform moveReference = cameraTransform != null ? cameraTransform : transform;
        Vector3 forward = Vector3.ProjectOnPlane(moveReference.forward, Vector3.up).normalized;
        Vector3 right = Vector3.Cross(Vector3.up, forward).normalized;
        Vector3 worldMove = Vector3.ClampMagnitude(right * horizontalInput + forward * verticalInput, 1f)
            * speed * Time.fixedDeltaTime;
        Vector3 newPosition = playerRigidbody.position + worldMove;
        playerRigidbody.MovePosition(newPosition);
    }
}