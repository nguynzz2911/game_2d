using UnityEngine;

public class PlayerMovementMobile : MonoBehaviour
{
    // 1. CÁC BIẾN ĐỂ TINH CHỈNH
    [Header("Movement Settings")]
    public float moveSpeed = 5f;
    public float jumpForce = 10f;
    public float climbSpeed = 3f;

    // 2. KẾT NỐI INPUT MOBILE
    [Header("Mobile Inputs")]
    public VirtualJoystick joystick; 

    // 3. KIỂM TRA MẶT ĐẤT
    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;
    private bool isGrounded = true;

    // --- 4. HỆ THỐNG ÂM THANH (MỚI) ---
    [Header("Audio Settings")]
    [Tooltip("Audio Source dùng để chạy (Loop = True)")]
    public AudioSource runningSource;
    [Tooltip("Audio Source dùng để nhảy (Loop = False)")]
    public AudioSource sfxSource;

    [Header("Audio Clips")]
    public AudioClip footstepSFX;
    public AudioClip jumpSFX;
    // ----------------------------------

    // 5. THAM CHIẾU & TRẠNG THÁI
    private Rigidbody2D rb;
    private Animator animator;
    private float moveInput;    
    private float verticalInput; 

    private bool isFacingRight = true;
    private bool isBlocking = false;
    private bool isClimbing = false;

    public LayerMask ladderLayer;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

        // Setup clip mặc định cho tiếng chạy
        if (runningSource != null && footstepSFX != null)
        {
            runningSource.clip = footstepSFX;
        }
    }

    void Update()
    {
        // --- 1. NHẬN INPUT TỪ JOYSTICK ---
        if (joystick != null)
        {
            moveInput = joystick.InputDirection.x;      
            verticalInput = joystick.InputDirection.y;  
        }

        // --- 2. XỬ LÝ CHẶN DI CHUYỂN KHI ĐỠ ĐÒN ---
        if (isBlocking)
        {
            moveInput = 0f; 
        }

        // --- 3. KIỂM TRA MẶT ĐẤT ---
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        // --- 4. GỬI DỮ LIỆU TỚI ANIMATOR ---
        bool isRunning = Mathf.Abs(moveInput) > 0.1f;
        animator.SetBool("isRunning", isRunning);
        animator.SetBool("isGrounded", isGrounded);

        // --- 5. XỬ LÝ LEO THANG ---
        HandleClimbing();

        // --- [MỚI] 6. XỬ LÝ ÂM THANH CHẠY ---
        HandleRunSound(isRunning);
    }

    void FixedUpdate()
    {
        if (!isClimbing)
        {
            rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);
        }
        else
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, verticalInput * climbSpeed);
        }

        if (moveInput > 0 && !isFacingRight && !isBlocking) Flip();
        else if (moveInput < 0 && isFacingRight && !isBlocking) Flip();
    }

    // --- [MỚI] HÀM XỬ LÝ ÂM THANH CHẠY ---
    void HandleRunSound(bool isRunning)
    {
        // Logic: Phải đang di chuyển, đang ở dưới đất, và KHÔNG leo thang
        bool shouldPlaySound = isRunning && isGrounded && !isClimbing;

        if (shouldPlaySound)
        {
            // Nếu chưa bật loa thì bật
            if (runningSource != null && !runningSource.isPlaying)
            {
                runningSource.pitch = 1f; 
                runningSource.Play();
            }
        }
        else
        {
            // Nếu dừng lại/nhảy/leo thang -> Tắt loa chạy
            if (runningSource != null && runningSource.isPlaying)
            {
                runningSource.Stop(); 
            }
        }
    }

    void HandleClimbing()
    {
        bool isTouchingLadder = Physics2D.OverlapCircle(transform.position, 0.3f, ladderLayer);

        if (isTouchingLadder && Mathf.Abs(verticalInput) > 0.1f)
        {
            isClimbing = true;
        }

        if (isClimbing)
        {
            rb.gravityScale = 0; 

            if (!isTouchingLadder)
            {
                isClimbing = false;
                rb.gravityScale = 3; 
            }
        }
        else
        {
            rb.gravityScale = 3;
        }

        animator.SetBool("isClimbing", isClimbing);
    }

    // --- CÁC HÀM GẮN VÀO NÚT BẤM (MOBILE UI) ---

    // 1. Gắn vào nút Nhảy
    public void OnJumpButton()
    {
        if (isGrounded && !isBlocking && !isClimbing)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);

            // --- [MỚI] PHÁT TIẾNG NHẢY ---
            if (sfxSource != null && jumpSFX != null)
            {
                sfxSource.pitch = Random.Range(0.9f, 1.1f);
                sfxSource.PlayOneShot(jumpSFX);
            }
            // -----------------------------
        }
    }

    public void OnBlockDown()
    {
        isBlocking = true;
    }

    public void OnBlockUp()
    {
        isBlocking = false;
    }

    void Flip()
    {
        isFacingRight = !isFacingRight;
        Vector3 scaler = transform.localScale;
        scaler.x *= -1;
        transform.localScale = scaler;
    }

    void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
    }
}