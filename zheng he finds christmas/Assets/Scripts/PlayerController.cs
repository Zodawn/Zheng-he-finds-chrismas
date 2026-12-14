using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    public float speed = 5f;
    public float rotationSpeed = 5f;
    public Vector2 moveInput;

    private Rigidbody playerRigidbody;
<<<<<<< HEAD
    public bool hasPowerup = false;
=======
>>>>>>> Objects

    void Awake()
    {
        playerRigidbody = GetComponent<Rigidbody>();
<<<<<<< HEAD
        playerRigidbody.constraints =
            RigidbodyConstraints.FreezeRotationX |
            RigidbodyConstraints.FreezeRotationZ;
=======
>>>>>>> Objects
    }

    void Update()
    {
        moveInput = Vector2.zero;
        var keyboard = Keyboard.current;
        if (keyboard != null)
        {
<<<<<<< HEAD
            if (keyboard.upArrowKey.isPressed) moveInput.y += 1f;
            if (keyboard.downArrowKey.isPressed) moveInput.y -= 1f;
            if (keyboard.rightArrowKey.isPressed) moveInput.x += 1f;
            if (keyboard.leftArrowKey.isPressed) moveInput.x -= 1f;
=======
            if (keyboard.wKey.isPressed) moveInput.y += 1f;
            if (keyboard.sKey.isPressed) moveInput.y -= 1f;
            if (keyboard.dKey.isPressed) moveInput.x += 1f;
            if (keyboard.aKey.isPressed) moveInput.x -= 1f;
>>>>>>> Objects
        }

        moveInput = Vector2.ClampMagnitude(moveInput, 1f);

<<<<<<< HEAD
=======
        var mouse = Mouse.current;
        if (mouse != null)
        {
            float turn = mouse.delta.ReadValue().x;
            playerRigidbody.MoveRotation(
                playerRigidbody.rotation *
                Quaternion.Euler(0f, turn * rotationSpeed * Time.deltaTime, 0f));
        }
>>>>>>> Objects
    }

    void FixedUpdate()
    {
        Vector3 movement = transform.TransformDirection(
            new Vector3(moveInput.x, 0f, moveInput.y) * speed);
        movement.y = playerRigidbody.linearVelocity.y;
        playerRigidbody.linearVelocity = movement;
    }
<<<<<<< HEAD
        private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Powerup"))
        {
            hasPowerup = true;
            Destroy(other.gameObject);
        }
    }

=======
>>>>>>> Objects
}