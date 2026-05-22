using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(CapsuleCollider))]
public class RB_FPSController : MonoBehaviour
{
    [Header("Hareket Ayarları")]
    [SerializeField] public float walkSpeed = 5f;
    [SerializeField] public float runSpeed = 8f;
    [SerializeField] private float crouchSpeed = 2.5f;
    [SerializeField] private float groundDrag = 6f;
    [SerializeField] private float airMultiplier = 0.4f;
    [SerializeField] private float jumpForce = 7f;
    
    [Header("Kamera Ayarları")]
    [SerializeField] private Camera playerCamera;
    [SerializeField] private float mouseSensitivity = 100f;
    [SerializeField] private float maxLookAngle = 80f;
    
    [Header("Zemin Kontrolü")]
    [SerializeField] private float groundCheckDistance = 0.2f;
    [SerializeField] private LayerMask groundMask = ~0;
    
    [Header("Sesler (Opsiyonel)")]
    [SerializeField] private AudioSource jumpSound;

    [Header("UI")]
    [SerializeField] private GameObject gameOverPanel;
    //[SerializeField] private Button restartButton;
    
    private Rigidbody rb;
    private float currentSpeed;
    private bool isGrounded;
    private Vector3 moveDirection;
    private float lookX;
    private float lookY;
    private bool isRunning;
    private bool isCrouching;
    private float originalHeight;
    private CapsuleCollider capsuleCollider;
    
    private float horizontalInput;
    private float verticalInput;
    
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        capsuleCollider = GetComponent<CapsuleCollider>();
        originalHeight = capsuleCollider.height;
        
        rb.freezeRotation = true;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
        
        Cursor.lockState = CursorLockMode.Locked;
        
        if (playerCamera == null)
            playerCamera = GetComponentInChildren<Camera>();
    }
    
    void Update()
    {
        HandleInput();
        MouseLook();
        GroundCheck();
        SpeedControl();
    }
    
    void FixedUpdate()
    {
        Move();
    }
    
    void HandleInput()
    {
        horizontalInput = Input.GetAxisRaw("Horizontal");
        verticalInput = Input.GetAxisRaw("Vertical");
        
        isRunning = Input.GetKey(KeyCode.LeftShift) && isGrounded;
        
        if (Input.GetKeyDown(KeyCode.C))
        {
            isCrouching = !isCrouching;
            capsuleCollider.height = isCrouching ? originalHeight * 0.5f : originalHeight;
            if (playerCamera != null)
                playerCamera.transform.localPosition = new Vector3(0, isCrouching ? 0.5f : 0.8f, 0);
        }
        
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            Jump();
        }
    }
    
    void Move()
    {
        Vector3 camForward = playerCamera.transform.forward;
        Vector3 camRight = playerCamera.transform.right;
        camForward.y = 0f;
        camRight.y = 0f;
        camForward.Normalize();
        camRight.Normalize();
        
        moveDirection = (camForward * verticalInput) + (camRight * horizontalInput);
        moveDirection = moveDirection.normalized;
        
        if (isRunning && !isCrouching)
            currentSpeed = runSpeed;
        else if (isCrouching)
            currentSpeed = crouchSpeed;
        else
            currentSpeed = walkSpeed;
        
        if (!isGrounded)
            currentSpeed *= airMultiplier;
        
        Vector3 targetVelocity = moveDirection * currentSpeed;
        targetVelocity.y = rb.linearVelocity.y;
        rb.linearVelocity = targetVelocity;
        
        if (isGrounded)
            rb.linearDamping = groundDrag;
        else
            rb.linearDamping = 0;
    }
    
    void Jump()
    {
        rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z); // Önce düşey hızı sıfırla
        rb.AddForce(transform.up * jumpForce, ForceMode.Impulse);
        
        if (jumpSound != null)
            jumpSound.Play();
    }
    
    void GroundCheck()
    {
        RaycastHit hit;
        float extraHeight = 0.1f;
        Vector3 rayOrigin = transform.position + capsuleCollider.center;
        
        if (Physics.Raycast(rayOrigin, Vector3.down, out hit, capsuleCollider.height / 2 + groundCheckDistance + extraHeight, groundMask))
        {
            isGrounded = true;
        }
        else
        {
            isGrounded = false;
        }
        
        Debug.DrawRay(rayOrigin, Vector3.down * (capsuleCollider.height / 2 + groundCheckDistance + extraHeight), isGrounded ? Color.green : Color.red);
    }
    
    void SpeedControl()
    {
        Vector3 flatVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
        if (flatVelocity.magnitude > currentSpeed)
        {
            Vector3 limitedVelocity = flatVelocity.normalized * currentSpeed;
            rb.linearVelocity = new Vector3(limitedVelocity.x, rb.linearVelocity.y, limitedVelocity.z);
        }
    }
    
    void MouseLook()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;
        
        transform.Rotate(Vector3.up * mouseX);
        
        lookY -= mouseY;
        lookY = Mathf.Clamp(lookY, -maxLookAngle, maxLookAngle);
        playerCamera.transform.localRotation = Quaternion.Euler(lookY, 0f, 0f);

    }
    public void Die()
    {
        Time.timeScale = 0f;
        gameOverPanel.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        Time.timeScale = 1f;
    }
}