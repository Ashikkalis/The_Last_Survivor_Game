using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public Vector2 sensitivity = new Vector2(100f, 100f);
    public float clampAngle = 85f;

    private Vector2 rotation = Vector2.zero;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        if (!target) return;

        rotation.x += Input.GetAxis("Mouse X") * sensitivity.x * Time.deltaTime;
        rotation.y -= Input.GetAxis("Mouse Y") * sensitivity.y * Time.deltaTime;
        rotation.y = Mathf.Clamp(rotation.y, -clampAngle, clampAngle);

        transform.rotation = Quaternion.Euler(rotation.y, rotation.x, 0);
        transform.position = target.position;
    }
}
