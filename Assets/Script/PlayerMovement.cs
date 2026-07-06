using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class PlayerMovement : MonoBehaviour
{
    // 1. CÁC BIẾN ĐỂ TINH CHỈNH
    public float moveSpeed = 5f;
    public float jumpForce = 10f;

    // 2. CÁC BIẾN ĐỂ KIỂM TRA MẶT ĐẤT
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;
    private bool isGrounded = true;

    // 3. THAM CHIẾU
    private Rigidbody2D rb;
    private float moveInput;
    private Animator animator; // Tham chiếu đến Animator

    // 4. BIẾN XOAY NHÂN VẬT (Flip)
    private bool isFacingRight = true;
    private bool isBlocking;

    //5. BIEN CHO NHAN VAT LEO THANG
    private bool isClimbing = false;
    private float verticalInput;
    public float climbSpeed = 3f;
    public LayerMask ladderLayer;

    [Header("Audio Settings")]
    [Tooltip("Kéo cái Audio Source CÓ tích Loop vào đây")]
    [SerializeField] private AudioSource runningSource; 

    [Tooltip("Kéo cái Audio Source KHÔNG tích Loop (của Combat) vào đây")]
    [SerializeField] private AudioSource sfxSource;     // <-- LOA MỚI CHO JUMP

    [Header("Audio Clips")]
    [SerializeField] private AudioClip footstepSFX;
    [SerializeField] private AudioClip jumpSFX;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>(); // Lấy component Animator

        // Setup mặc định cho tiếng chạy nếu chưa gán
        if (runningSource != null && footstepSFX != null)
        {
            runningSource.clip = footstepSFX;
        }
    }

    void Update()
    {
        isBlocking = Input.GetKey(KeyCode.L);
        // --- XỬ LÝ DI CHUYỂN TRÁI/PHẢI ---
        if (!isBlocking) // <-- MỚI
        {
            if (Input.GetKey(KeyCode.D))
            {
                moveInput = 1f;
            }
            else if (Input.GetKey(KeyCode.A))
            {
                moveInput = -1f;
            }
            else
            {
                moveInput = 0f;
            }
        }
        else
        {
            // Nếu đang đỡ, ép nhân vật đứng yên
            moveInput = 0f; // <-- MỚI
        }

        // --- XỬ LÝ NHẢY ---
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        if (Input.GetKeyDown(KeyCode.W) && isGrounded)
        {
            // --- PHÁT ÂM THANH JUMP (MỚI) ---
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);

            if (sfxSource != null && jumpSFX != null)
            {
                // Thay đổi cao độ chút xíu cho tự nhiên
                sfxSource.pitch = Random.Range(0.9f, 1.1f);
                sfxSource.PlayOneShot(jumpSFX);
            }
        }
        
        // --- GỬI DỮ LIỆU TỚI ANIMATOR --- // 
        
        // 1. Gửi giá trị "isRunning" (ĐÃ SỬA)
        // Kiểm tra xem có đang di chuyển hay không (moveInput khác 0)
        // Dùng Mathf.Abs > 0.1f để an toàn hơn là so sánh với 0
        bool isRunning = Mathf.Abs(moveInput) > 0.1f;
        
        // Gửi giá trị true/false tới tham số "isRunning" trong Animator
        animator.SetBool("isRunning", isRunning); 
        
        // 2. Gửi trạng thái "isGrounded" (VẪN GIỮ NGUYÊN)
        // Bạn sẽ cần tham số "isGrounded" (kiểu Bool) trong Animator
        // để xử lý animation Nhảy/Rơi
        animator.SetBool("isGrounded", isGrounded);
        // --- LEO THANG ---
        verticalInput = Input.GetAxisRaw("Vertical"); // W/S hoặc ↑/↓

        // Nếu đang chạm thang (OverlapCircle)
        bool isTouchingLadder = Physics2D.OverlapCircle(transform.position, 0.3f, ladderLayer);

        if (isTouchingLadder && Mathf.Abs(verticalInput) > 0.1f)
        {
            isClimbing = true;
        }

        if (isClimbing)
        {
            rb.gravityScale = 0; // tắt rơi
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, verticalInput * climbSpeed);

            // Nếu rời khỏi thang
            if (!isTouchingLadder)
            {
                isClimbing = false;
                rb.gravityScale = 3; // bật lại trọng lực
            }
        }
        else
        {
            rb.gravityScale = 3;
        }
        animator.SetBool("isClimbing", isClimbing);
        HandleRunSound(moveInput);
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);

        // --- XỬ LÝ QUAY MẶT NHÂN VẬT (Flip) ---
        if (moveInput > 0 && !isFacingRight)
        {
            Flip();
        }
        else if (moveInput < 0 && isFacingRight)
        {
            Flip();
        }
    }

    void HandleRunSound(float moveInput)
    {
        // 1. Điều kiện để chạy: Có bấm nút di chuyển (khác 0) VÀ Đang ở dưới đất
        // (Bạn cần thay thế biến 'isGrounded' bằng biến thực tế trong code của bạn)
        bool isRunning = Mathf.Abs(moveInput) > 0.1f && isGrounded;

        if (isRunning)
        {
            // Bật loa chạy (chỉ dùng runningSource)
            if (runningSource != null && !runningSource.isPlaying)
            {
                runningSource.pitch = 1f; // Reset pitch chuẩn cho tiếng chạy
                runningSource.Play();
            }
        }
        else
        {
            // Tắt loa chạy (KHÔNG ẢNH HƯỞNG đến sfxSource đang phát tiếng Jump)
            if (runningSource != null && runningSource.isPlaying)
            {
                runningSource.Stop(); 
            }
        }
    }

    // Hàm để quay mặt nhân vật
    void Flip()
    {
        isFacingRight = !isFacingRight;
        Vector3 scaler = transform.localScale;
        scaler.x *= -1;
        transform.localScale = scaler;
    }
    
    void OnDrawGizmosSelected()
    {
        if (groundCheck == null)
            return;

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
    }
}