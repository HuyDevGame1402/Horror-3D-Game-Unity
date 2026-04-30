using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement and Gravity")]
    public float speed = 5f;
    public float gravity = -9.81f;
    private float currentSpeed = 0f;
    private float moveForwardBackward = 0f;
    private float moveLeftRight = 0f;
    private Vector3 move = Vector3.zero;

    private CharacterController characterController;
    private Vector3 velocity;
    private bool isGrounded;

    [Header("Camera")]
    public float mouseSensitivity = 2f;
    private float mouseX;
    private float mouseY;
    private float verticalLookRotation = 0f;

    private void Start()
    {
        characterController = GetComponent<CharacterController>();
    }

    private void Update()
    {
        isGrounded = characterController.isGrounded;

        if(isGrounded && velocity.y < 0)
        {
            velocity.y = -2f; 
        }
        HandleCameraMovement();
        HandlePlayerMovement();
        velocity.y += gravity * Time.deltaTime;
        characterController.Move(velocity * Time.deltaTime);

    }

    private void HandlePlayerMovement()
    {
        currentSpeed = speed;
        moveForwardBackward = Input.GetAxis("Vertical") * currentSpeed;
        moveLeftRight = Input.GetAxis("Horizontal") * currentSpeed;
        move = transform.right * moveLeftRight + transform.forward * moveForwardBackward;
        characterController.Move(move * Time.deltaTime);
    }
    private void HandleCameraMovement()
    {
        mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;
        transform.Rotate(Vector3.up * mouseX);
        verticalLookRotation = Camera.main.transform.localEulerAngles.x - mouseY;
        Camera.main.transform.localRotation = Quaternion.Euler(verticalLookRotation, 0,0);
    }
}
