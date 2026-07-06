using UnityEngine;

public class Player2Movement : MonoBehaviour
{
    // 1. CÁC BIẾN ĐỂ TINH CHỈNH
    public float moveSpeed = 5f;
    public float jumpForce = 10f;

    // 2. CÁC BIẾN ĐỂ KIỂM TRA MẶT ĐẤT
    private bool isGrounded;
    public Transform groundCheck;
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;

    // 3. THAM CHIẾU
    private Rigidbody2D rb;
    private float moveInput;
    private Animator animator; // Tham chiếu đến Animator

    // 4. BIẾN XOAY NHÂN VẬT (Flip)
    private bool isFacingRight = true;
    //5. BIEN CHO NHAN VAT LEO THANG
    private bool isClimbing = false;
    private float verticalInput;
    public float climbSpeed = 3f;
    public LayerMask ladderLayer;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>(); // Lấy component Animator
    }

    void Update()
    {
        // --- XỬ LÝ DI CHUYỂN TRÁI/PHẢI ---
        if (Input.GetKey(KeyCode.RightArrow)) // <-- ĐÃ SỬA
        {
            moveInput = 1f; // Mũi tên Phải -> đi sang phải
        }
        else if (Input.GetKey(KeyCode.LeftArrow)) // <-- ĐÃ SỬA
        {
            moveInput = -1f; // Mũi tên Trái -> đi sang trái
        }
        else
        {
            moveInput = 0f;
        }

        // --- XỬ LÝ NHẢY ---
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);

        if (Input.GetKeyDown(KeyCode.UpArrow) && isGrounded) // <-- ĐÃ SỬA
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce); // <-- ĐÃ SỬA
        }
        
        // --- GỬI DỮ LIỆU TỚI ANIMATOR --- // 
        
        bool isRunning = Mathf.Abs(moveInput) > 0.1f;
        
        animator.SetBool("isRunning", isRunning); 
        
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
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y); // <-- ĐÃ SỬA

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