using UnityEngine;
using UnityEngine.InputSystem;

public class FollowPlayer : MonoBehaviour
{
    public GameObject Player;
    public Vector3 focalPointOffset = new Vector3(0, 1.5f, 0);
    public float distance = 10f;
    public float height = 4f;
    public float mouseSensitivity = 4f;
    public float minPitch = -20f;
    public float maxPitch = 80f;

    private float yaw;
    private float pitch = 20f;

    void LateUpdate()
    {
        if (Player == null)
        {
            return;
        }

        var mouse = Mouse.current;
        if (mouse != null)
        {
            Vector2 mouseDelta = mouse.delta.ReadValue();
            yaw += mouseDelta.x * mouseSensitivity * Time.deltaTime;
            pitch -= mouseDelta.y * mouseSensitivity * Time.deltaTime;
            pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
        }

        Vector3 focalPoint = Player.transform.position + focalPointOffset;
        Quaternion orbitRotation = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 positionOffset = orbitRotation * new Vector3(0f, height, -distance);

        transform.position = focalPoint + positionOffset;
        transform.LookAt(focalPoint);
    }
}