using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement and Gravity")]
    public float speed = 5f; // tốc độ
    public float gravity = -9.81f; // trọng lực
    private float currentSpeed = 0f; // tốc độ hiện tại
    private float moveForwardBackward = 0f; // input từ phím WS
    private float moveLeftRight = 0f; // input AD
    private Vector3 move = Vector3.zero; // vector di chuyển tích hợp hg + tốc độ

    // component nv
    private CharacterController characterController;
    private Vector3 velocity; // vận tốc theo trục y
    private bool isGrounded; // check chạm đất

    [Header("Camera")]
    public float mouseSensitivity = 2f; // độ nhạy của chuột
    private float mouseX; // input chuột
    private float mouseY;
    private float verticalLookRotation = 0f; // góc nhìn lên xuống trục X

    [Header("Jump and Crouch")]
    public float crouchSpeed = 2.5f; // tốc độ khi cúi
    public float jumpHeight = 1.5f; //  độ cao nhảy
    public float crouchHeight = 1f; // chiều cao collider khi cúi / đứng
    public float standHeight = 2f;
    public bool isCrouching = false; // trạng thái cúi

    private void Start()
    {
        characterController = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;
    }

    private void Update()
    {
        // check chạm đất
        isGrounded = characterController.isGrounded;

        // fix trọng lực tránh bị rơi tự do
        if(isGrounded && velocity.y < 0)
        {
            velocity.y = -2f; 
        }

        // camera move
        HandleCameraMovement();
        // player move
        HandlePlayerMovement();

        // cộng gravity vào vận tốc trọng lực
        velocity.y += gravity * Time.deltaTime;
        // di chuyển nv theo vận tốc trọng lực
        characterController.Move(velocity * Time.deltaTime);
        if (Input.GetKeyDown(KeyCode.Space))
        {
            // Input nhảy
            HandleJump();
        }
        if (Input.GetKeyDown(KeyCode.C))
        {
            // Input cúi
            HandleCrouch();
        }

    }

    private void HandlePlayerMovement()
    {
        // chỉnh tốc độ nếu cúi đi chậm k thì đi bình thg
        currentSpeed = isCrouching ? crouchSpeed : speed;
        
        moveForwardBackward = Input.GetAxis("Vertical") * currentSpeed;
        moveLeftRight = Input.GetAxis("Horizontal") * currentSpeed;
        // lấy move hướng di chuyển = hg ngang * vs input ngang * tốc độ
        // + vs vector hg trc mặt forward là ra hg di chuyển
        move = transform.right * moveLeftRight + transform.forward * moveForwardBackward;
        // move di chuyển theo hg đó
        characterController.Move(move * Time.deltaTime);
    }
    private void HandleCameraMovement()
    {
        // lấy input theo chuột * độ nhạy chuột
        mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;
        // quay nhân vật theo trục Y
        // mouseX là input ngang tức nhân vật quay trái phải thì trục Y là trục thẳng đứng
        // nên quay trục đó theo mouseX
        transform.Rotate(Vector3.up * mouseX);
        // do hệ trục Euler thì ngẩng lên giảm góc X
        // xuống thì tăng 
        // => di chuột lên thì thg mouseY dương mà logic di chuột lên là ngẩng lên
        // => trừ đi mouseY
        verticalLookRotation = Camera.main.transform.localEulerAngles.x - mouseY;
        Camera.main.transform.localRotation = Quaternion.Euler(verticalLookRotation, 0,0);
    }

    public void HandleJump()
    {
        // chỉ nhảy khi đang chạm đất và k cúi
        if (isGrounded && !isCrouching)
        {
            // công thức tính độ cao h = căn bậc 2 của (-2 * g * h)
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }
    }
    public void HandleCrouch()
    {
        // chuyển nếu đang cúi thì k cúi còn chưa thì cúi
        isCrouching = !isCrouching;
        // chỉnh chiều cao collider theo cúi hay k
        characterController.height = isCrouching ? crouchHeight : standHeight;
        // thay đổi độ rộng collider theo cúi hay k tránh bị kẹt
        characterController.radius = isCrouching ? 0.2f : 0.5f;
    }
}
