using UnityEngine;

public class PlayerLook : MonoBehaviour
{
    [SerializeField] private Vector2 mouseSensitivity = Vector2.one;
    private Vector2 rotation;

    private Vector2 GetInput()
    {
        Vector2 input = new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y"));

        if (Input.GetMouseButtonDown(0))
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        return input;
    }

    private void Update()
    {
        Vector2 wantedVelocity = GetInput() * mouseSensitivity;
        rotation += wantedVelocity;
        transform.localEulerAngles = new Vector3(rotation.y, rotation.x, 0f);
    }
}
