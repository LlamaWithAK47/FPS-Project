
using UnityEngine;

public class FirstPersonCamera : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform playerBody;

    [Header("Camera Settings")]
    [SerializeField] private float mouseSensitivity = 2f;
    [SerializeField] private float maxLookAngle = 85f;
    [SerializeField] private bool invertY = false;
    [SerializeField] private bool lockCursorOnStart = true;

    private float xRotation = 0f;
    private bool cursorLocked;

    private void Awake()
    {
        // Automatically find the player object if not assigned.
        if (playerBody == null)
            playerBody = transform.parent;

        if (playerBody == null)
        {
            Debug.LogError("FirstPersonCamera: Assign a Player Body Transform.");
            enabled = false;
        }
    }

    private void Start()
    {
        if (lockCursorOnStart)
            LockCursor();
    }

    private void Update()
    {
        // Unlock the cursor with Escape.
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            UnlockCursor();
        }
        // Click to lock the cursor again.
        else if (!cursorLocked && Input.GetMouseButtonDown(0))
        {
            LockCursor();
        }

        if (!cursorLocked)
            return;

        // Read mouse movement.
        float mouseX = Input.GetAxisRaw("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxisRaw("Mouse Y") * mouseSensitivity;

        // Rotate the camera vertically.
        xRotation += invertY ? mouseY : -mouseY;
        xRotation = Mathf.Clamp(xRotation, -maxLookAngle, maxLookAngle);

        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        // Rotate the player horizontally.
        playerBody.Rotate(Vector3.up * mouseX);
    }

    private void LockCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        cursorLocked = true;
    }

    private void UnlockCursor()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        cursorLocked = false;
    }

    private void OnDisable()
    {
        UnlockCursor();
    }
}
