using UnityEngine;

public class CameraFollow1 : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0, 2, -4); // Camera position relative to the player
    public float rotationSpeed = 5f; // Mouse rotation speed

    private float currentRotationX = 0f;
    private float currentRotationY = 0f;

    void Update()
    {
        if (target == null) return;

        float mouseX = Input.GetAxis("Mouse X") * rotationSpeed;
        float mouseY = Input.GetAxis("Mouse Y") * rotationSpeed;

        currentRotationX += mouseX;
        currentRotationY -= mouseY;
        currentRotationY = Mathf.Clamp(currentRotationY, -35, 60); // Clamp vertical look

        // Rotate the camera around the player
        Quaternion rotation = Quaternion.Euler(currentRotationY, currentRotationX, 0);
        Vector3 desiredPosition = target.position + rotation * offset;

        transform.position = desiredPosition;
        transform.LookAt(target.position + Vector3.up * 1.5f); // Look a little above player's pivot
    }
}
