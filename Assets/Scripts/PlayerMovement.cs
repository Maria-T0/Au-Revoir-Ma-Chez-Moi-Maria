using System.Collections;
using System.Collections.Generic;   
using UnityEngine;

public class playerMovement : MonoBehaviour
{
    public float speed = 0f;
    public Rigidbody playerRigidbody;

    private float horizontalInput;
    private float verticalInput;

    void Start()
    {

        if (playerRigidbody == null)
        {
            playerRigidbody = GetComponent<Rigidbody>();
        }

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        // Read inputs in Update for responsiveness.
        horizontalInput = Input.GetAxis("Horizontal");
        verticalInput = Input.GetAxis("Vertical");
    }

    void FixedUpdate()
    {
        if (playerRigidbody != null)
        {
            // Movement using Rigidbody to respect physics.
            Vector3 localMove = new Vector3(horizontalInput, 0f, verticalInput);
            Vector3 worldMove = transform.TransformDirection(localMove) * speed * Time.fixedDeltaTime;
            Vector3 newPosition = playerRigidbody.position + worldMove;
            playerRigidbody.MovePosition(newPosition);
        }
        else
        {
            // Fallback to transform-based movement if no Rigidbody was provided.
            transform.Translate(Vector3.forward * Time.deltaTime * speed * verticalInput);
            transform.Translate(Vector3.right * Time.deltaTime * speed * horizontalInput);
        }
    }
}