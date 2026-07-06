using UnityEngine;
using System.Collections;

public class BossJumpAttack : MonoBehaviour
{
    [Header("Jump Settings")]
    public float horizontalForce = 5f;
    public float jumpForce = 10f;

    public float buildupTime = 0.35f;   // thời gian FK-Jump-Anticipate
    public float landingCheckDistance = 0.2f;

    [Header("Animation Names")]
    public string anticipateTrigger = "FK-Jump-Anticipate";
    public string jumpTrigger = "FK-JumpAttack";
    public string fallTrigger = "FK-Fall";     // nếu bạn có animation rơi
    public string landTrigger = "FK-JumpAttack-Land";

    public bool shakeCameraOnLanding = true;

    private Rigidbody2D rb;
    private Animator anim;
    private Transform player;

    private bool isJumping = false;
    private bool isGrounded = false;

    [Header("Ground Check")]
    public LayerMask groundLayer;
    public Transform groundCheck;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponentInChildren<Animator>();

        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null) player = p.transform;
    }

    void Update()
    {
        CheckGround();
        HandleFallAnimation();
    }

    //===========================//
    //   PUBLIC – GỌI KHI CẦN    //
    //===========================//
    public void StartJumpAttack()
    {
        if (!isJumping && isGrounded)
            StartCoroutine(JumpRoutine());
    }

    //===========================//
    //         LOGIC JUMP        //
    //===========================//
    IEnumerator JumpRoutine()
    {
        isJumping = true;

        // 1. Anticipate (FK gồng trước khi nhảy)
        anim.SetTrigger(anticipateTrigger);
        yield return new WaitForSeconds(buildupTime);

        // 2. Hướng nhảy về phía player
        int direction = player.position.x < transform.position.x ? -1 : 1;

        // 3. Nhảy thật sự
        anim.SetTrigger(jumpTrigger);
        rb.linearVelocity = Vector2.zero;
        rb.AddForce(new Vector2(horizontalForce * direction, jumpForce), ForceMode2D.Impulse);

        // 4. Đợi rơi xuống
        while (!isGrounded)
            yield return null;

        // 5. Hạ cánh
        anim.SetTrigger(landTrigger);

        // Camera shake
        if (shakeCameraOnLanding)
        {
            // Uncomment nếu bạn có camera:
            // CameraController.Instance.ShakeCamera(0.4f);
        }

        isJumping = false;
    }

    //===========================//
    //          CHECK LAND       //
    //===========================//
    void CheckGround()
    {
        if (groundCheck == null)
        {
            // fallback – chạm bằng collider chân
            isGrounded = rb.linearVelocity.y == 0;
            return;
        }

        isGrounded = Physics2D.Raycast(groundCheck.position, Vector2.down, landingCheckDistance, groundLayer);
    }

    //===========================//
    //    FALL ANIMATION UPDATE  //
    //===========================//
    void HandleFallAnimation()
    {
        if (rb.linearVelocity.y < -0.1f)   // đang rơi
            anim.SetTrigger(fallTrigger);
    }
}
