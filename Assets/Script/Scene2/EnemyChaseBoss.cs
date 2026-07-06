using UnityEngine;
using System.Collections;

public class EnemyChaseBoss : MonoBehaviour
{
    [Header("Combat")]
    public float detectionRange = 6f;
    public float attackRange = 1.6f;
    public float attackDelay = 2.5f;
    public int attackDamage = 8;

    [Header("Jump Skill")]
    public float jumpRange = 4f;       
    public float jumpCooldown = 5f;    
    private float nextJumpTime = 0f;

    [Header("References")]
    public LayerMask playerLayer;
    public Transform attackPoint;

    private Rigidbody2D rb;
    private Animator anim;
    private Transform player;

    private bool isFacingRight = true;
    private float nextAttackTime = 0f;

    private BossJumpAttack jumpSkill;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();

        jumpSkill = GetComponent<BossJumpAttack>();

        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null)
            player = p.transform;
    }

    void Update()
    {
        if (player == null) return;

        float distanceToPlayer = Vector2.Distance(transform.position, player.position);

        FacePlayer(player.position.x);

        // ==========================
        //    ƯU TIÊN SKILL JUMP
        // ==========================
        if (distanceToPlayer <= jumpRange && Time.time >= nextJumpTime)
        {
            rb.linearVelocity = Vector2.zero;

            jumpSkill.StartJumpAttack();
            nextJumpTime = Time.time + jumpCooldown;

            return;
        }

        // ==========================
        //        TẤN CÔNG
        // ==========================
        if (distanceToPlayer <= attackRange)
        {
            rb.linearVelocity = Vector2.zero;

            if (Time.time >= nextAttackTime)
                Attack();

            return;
        }

        // ==========================
        //  PLAYER XA → BOSS ĐỨNG IM
        // ==========================
        rb.linearVelocity = Vector2.zero;
    }

    // ==========================
    //         ATTACK
    // ==========================
    void Attack()
    {
        anim.SetTrigger("Attack");
        nextAttackTime = Time.time + attackDelay;

        StartCoroutine(ApplyDamageAfterDelay());
    }

    IEnumerator ApplyDamageAfterDelay()
    {
        yield return new WaitForSeconds(0.4f); // delay trúng đòn

        Collider2D[] hitPlayers = Physics2D.OverlapCircleAll(
            attackPoint.position,
            attackRange,
            playerLayer
        );

        foreach (Collider2D hit in hitPlayers)
        {
            PlayerCombat p1 = hit.GetComponent<PlayerCombat>();
            if (p1 != null) p1.TakeDamage(attackDamage);

            Player2Combat p2 = hit.GetComponent<Player2Combat>();
            if (p2 != null) p2.TakeDamage(attackDamage);
        }
    }

    // ==========================
    //       FACE PLAYER
    // ==========================
    void FacePlayer(float targetX)
    {
        if (targetX > transform.position.x && !isFacingRight)
            Flip();
        else if (targetX < transform.position.x && isFacingRight)
            Flip();
    }

    void Flip()
    {
        isFacingRight = !isFacingRight;
        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }

    // ==========================
    //      DRAW RANGES
    // ==========================
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);

        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, jumpRange);
    }
}
