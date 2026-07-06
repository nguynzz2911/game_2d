using UnityEngine;
using System.Collections;

public class BossAI : MonoBehaviour 
{
    public float moveSpeed = 2f;

    [Header("Combat Settings")]
    public float detectionRange = 15f; // Boss nên có tầm nhìn xa hơn
    public float attackRange = 2.5f;   // Boss nên có tầm đánh xa hơn
    public int attackDamage = 35;      // <-- ĐÃ SỬA SÁT THƯƠNG
    
    [Header("Skill Cooldowns")]
    public float skill1Cooldown = 2f;  // <-- THEO YÊU CẦU
    public float skill2Cooldown = 5f;  // <-- THEO YÊU CẦU
    public float skill3Cooldown = 10f; // <-- THEO YÊU CẦU
    
    [Header("Skill Settings")]
    public float attackDamageDelay = 0.4f; // Delay trước khi gây sát thương (giống Enemy)
    
    // Biến lưu thời gian hồi chiêu
    private float nextSkill1Time = 0f;
    private float nextSkill2Time = 0f;
    private float nextSkill3Time = 0f;

    [Header("References")]
    public LayerMask playerLayer;
    public Transform attackPoint; // Vị trí ra đòn
    
    private Transform[] players;
    private Transform targetPlayer;

    private Rigidbody2D rb;
    private Animator anim;
    private bool isFacingRight = true;
    
    // (Đã xóa 'hasSpottedPlayer', boss luôn luôn đuổi)

    #region Core AI Logic 
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();

        GameObject[] playerObjects = GameObject.FindGameObjectsWithTag("Player");
        players = new Transform[playerObjects.Length];
        for (int i = 0; i < playerObjects.Length; i++)
        {
            players[i] = playerObjects[i].transform;
        }

        anim.SetBool("isRunning", true); // Boss luôn trong trạng thái đuổi
    }

    void Update()
    {
        if (players.Length == 0) { return; } 
        targetPlayer = GetClosestPlayer();
        if (targetPlayer == null) { return; } 

        float distanceToPlayer = Vector2.Distance(transform.position, targetPlayer.position);

        // (Đã xóa logic 'hasSpottedPlayer')
        
        FaceTarget(targetPlayer.position.x);

        // NẾU TRONG TẦM ĐÁNH
        if (distanceToPlayer <= attackRange)
        {
            rb.linearVelocity = Vector2.zero; // Sửa: Dùng velocity
            anim.SetBool("isRunning", false);
            
            // --- LOGIC TẤN CÔNG CỦA BOSS ---
            // Ưu tiên chiêu mạnh nhất (Skill 3) trước
            if (Time.time >= nextSkill3Time)
            {
                Attack(3);
            }
            // Nếu Skill 3 chưa hồi, thử Skill 2
            else if (Time.time >= nextSkill2Time)
            {
                Attack(2);
            }
            // Nếu cả 2 chưa hồi, thử Skill 1
            else if (Time.time >= nextSkill1Time)
            {
                Attack(1);
            }
            // (Nếu tất cả đang cooldown, boss sẽ đứng im)
        }
        // NẾU NGOÀI TẦM ĐÁNH
        else
        {
            // Đuổi theo Player
            Vector2 direction = (targetPlayer.position - transform.position).normalized;
            rb.linearVelocity = new Vector2(direction.x * moveSpeed, rb.linearVelocity.y); // Sửa: Dùng velocity
            anim.SetBool("isRunning", true);
        }
    }

    Transform GetClosestPlayer()
    {
        Transform closest = null;
        float minDistance = Mathf.Infinity;
        Vector3 currentPosition = transform.position;
        foreach (Transform player in players)
        {
            if (player == null) continue; 
            float distance = Vector2.Distance(player.position, currentPosition);
            if (distance < minDistance)
            {
                minDistance = distance;
                closest = player;
            }
        }
        return closest;
    }
    #endregion

    // --- HÀM ATTACK (ĐÃ SỬA) ---
    // Giờ nó sẽ nhận ID của skill
    void Attack(int skillID)
    {
        string triggerName = "";

        if (skillID == 1)
        {
            triggerName = "Skill1";
            nextSkill1Time = Time.time + skill1Cooldown; // Đặt hồi chiêu Skill 1
        }
        else if (skillID == 2)
        {
            triggerName = "Skill2";
            nextSkill2Time = Time.time + skill2Cooldown; // Đặt hồi chiêu Skill 2
        }
        else if (skillID == 3)
        {
            triggerName = "Skill3";
            nextSkill3Time = Time.time + skill3Cooldown; // Đặt hồi chiêu Skill 3
        }

        // 1. Kích hoạt animation (Skill1, Skill2, hoặc Skill3)
        anim.SetTrigger(triggerName);

        // 2. GỌI COROUTINE ĐỂ GÂY SÁT THƯƠNG SAU
        StartCoroutine(ApplyDamageAfterDelay());
    }

    // --- COROUTINE (Không đổi, vẫn dùng 'attackDamageDelay') ---
    IEnumerator ApplyDamageAfterDelay()
    {
        yield return new WaitForSeconds(attackDamageDelay);

        if (attackPoint == null)
        {
            yield break; 
        }

        Collider2D[] hitPlayers = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, playerLayer);

        foreach(Collider2D player in hitPlayers)
        {
            PlayerCombat p1 = player.GetComponent<PlayerCombat>();
            if (p1 != null)
            {
                p1.TakeDamage(attackDamage); // Gây 35 sát thương
            }

            Player2Combat p2 = player.GetComponent<Player2Combat>();
            if (p2 != null)
            {
                p2.TakeDamage(attackDamage); // Gây 35 sát thương
            }
        }
    }


    // --- CÁC HÀM KHÁC (Không đổi) ---
    void Flip()
    {
        isFacingRight = !isFacingRight;
        Vector3 scaler = transform.localScale;
        scaler.x *= -1;
        transform.localScale = scaler;
    }

    void FaceTarget(float targetX)
    {
        if (targetX > transform.position.x && !isFacingRight)
        {
            Flip();
        }
        else if (targetX < transform.position.x && isFacingRight)
        {
            Flip();
        }
    }
    
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}