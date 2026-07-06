using UnityEngine;
using System.Collections;

public class EnemyChase : MonoBehaviour 
{
    public float moveSpeed = 2f;

    [Header("Combat Settings")]
    public float detectionRange = 5f;
    public float attackRange = 1.5f;
    public float attackDelay = 2.5f; 
    public int attackDamage = 5;
    
    public float attackDamageDelay = 0.4f; 
    private bool isHurting = false;
    private float nextAttackTime = 0f;

    [Header("References")]
    public LayerMask playerLayer;
    public Transform attackPoint;
    
    // Đổi logic tìm kiếm player
    private Transform[] players; // Danh sách player
    private Transform targetPlayer;
    private float searchTimer = 0f; // Bộ đếm thời gian tìm player

    private Rigidbody2D rb;
    private Animator anim;
    private bool isFacingRight = true;
    private bool hasSpottedPlayer = false;

    [Header("Audio Settings")]
    public AudioSource audioSource;
    public AudioClip alertSFX;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();

        if (audioSource == null) audioSource = GetComponent<AudioSource>();

        // Tìm player ngay lần đầu
        RefreshPlayerList();

        anim.SetBool("isRunning", false); 
    }

    void Update()
    {
        if (isHurting) return;

        // --- [MỚI] QUÉT LẠI PLAYER MỖI 0.5 GIÂY ---
        // Khắc phục lỗi: Player Mobile sinh ra sau khi Enemy đã Start
        searchTimer -= Time.deltaTime;
        if (searchTimer <= 0f)
        {
            RefreshPlayerList();
            searchTimer = 0.5f; // Reset bộ đếm 0.5s
        }
        // ------------------------------------------

        // Nếu danh sách rỗng sau khi quét -> Đứng im
        if (players == null || players.Length == 0) 
        {
            anim.SetBool("isRunning", false);
            return; 
        }

        targetPlayer = GetClosestPlayer();
        
        // Nếu không tìm được ai gần nhất (hoặc tất cả đã chết/bị destroy)
        if (targetPlayer == null) 
        {
            anim.SetBool("isRunning", false);
            return; 
        }

        // --- LOGIC DI CHUYỂN ---
        float distanceToPlayer = Vector2.Distance(transform.position, targetPlayer.position);

        if (hasSpottedPlayer == false)
        {
            if (distanceToPlayer <= detectionRange) 
            { 
                hasSpottedPlayer = true; 
                PlayAlertSound(); 
            }
            else { return; }
        }

        FaceTarget(targetPlayer.position.x);

        if (distanceToPlayer <= attackRange)
        {
            rb.linearVelocity = Vector2.zero;
            anim.SetBool("isRunning", false);
            if (Time.time >= nextAttackTime)
            {
                Attack();
            }
        }
        else
        {
            Vector2 direction = (targetPlayer.position - transform.position).normalized;
            rb.linearVelocity = new Vector2(direction.x * moveSpeed, rb.linearVelocity.y);
            anim.SetBool("isRunning", true);
        }
    }

    // --- [MỚI] HÀM LÀM MỚI DANH SÁCH PLAYER ---
    void RefreshPlayerList()
    {
        GameObject[] playerObjects = GameObject.FindGameObjectsWithTag("Player");
        
        // Debug cho bạn xem nó tìm thấy mấy người
        // Debug.Log("Enemy tìm thấy: " + playerObjects.Length + " players.");

        players = new Transform[playerObjects.Length];
        for (int i = 0; i < playerObjects.Length; i++)
        {
            players[i] = playerObjects[i].transform;
        }
    }

    Transform GetClosestPlayer()
    {
        Transform closest = null;
        float minDistance = Mathf.Infinity;
        Vector3 currentPosition = transform.position;
        
        if (players == null) return null;

        foreach (Transform player in players)
        {
            if (player == null) continue; // Bỏ qua player đã chết/bị hủy
            
            float distance = Vector2.Distance(player.position, currentPosition);
            if (distance < minDistance)
            {
                minDistance = distance;
                closest = player;
            }
        }
        return closest;
    }

    // --- CÁC HÀM CŨ GIỮ NGUYÊN ---
    void PlayAlertSound()
    {
        if (audioSource != null && alertSFX != null)
        {
            audioSource.pitch = Random.Range(0.9f, 1.1f);
            audioSource.PlayOneShot(alertSFX);
        }
    }

    void Attack()
    {
        anim.SetTrigger("Attack");
        nextAttackTime = Time.time + attackDelay;
        StartCoroutine(ApplyDamageAfterDelay()); 
    }

    // --- COROUTINE ĐÃ SỬA: ĐÁNH THEO TAG (KHÔNG QUAN TÂM LAYER) ---
    IEnumerator ApplyDamageAfterDelay()
    {
        // 1. Chờ delay đánh (để khớp animation)
        yield return new WaitForSeconds(attackDamageDelay);

        if (attackPoint == null) 
        {
            Debug.LogError("❌ LỖI: Enemy chưa có AttackPoint!");
            yield break;
        }

        Debug.Log("⚔️ Enemy vung kiếm...");

        // 2. QUAN TRỌNG: Xóa bỏ 'playerLayer' ở đây.
        // Hàm này sẽ trả về TẤT CẢ mọi thứ nằm trong vùng đánh (bao gồm cả đất, tường, player...)
        Collider2D[] hitObjects = Physics2D.OverlapCircleAll(attackPoint.position, attackRange);

        foreach(Collider2D hitObj in hitObjects)
        {
            // 3. LỌC BẰNG TAG: Chỉ xử lý nếu cái đó có Tag là "Player"
            if (hitObj.CompareTag("Player"))
            {
                Debug.Log($"   ✅ Trúng Player: {hitObj.name}");

                // --- GÂY SÁT THƯƠNG CHO PLAYER MOBILE ---
                PlayerCombatMobile pMobile = hitObj.GetComponent<PlayerCombatMobile>();
                if (pMobile != null)
                {
                    pMobile.TakeDamage(attackDamage);
                }

                // --- GÂY SÁT THƯƠNG CHO PLAYER PC (CŨ) ---
                PlayerCombat p1 = hitObj.GetComponent<PlayerCombat>();
                if (p1 != null)
                {
                    p1.TakeDamage(attackDamage);
                }
                
                // --- PLAYER 2 (NẾU CÓ) ---
                Player2Combat p2 = hitObj.GetComponent<Player2Combat>();
                if (p2 != null)
                {
                    p2.TakeDamage(attackDamage);
                }
            }
        }
    }

    void Flip()
    {
        isFacingRight = !isFacingRight;
        Vector3 scaler = transform.localScale;
        scaler.x *= -1;
        transform.localScale = scaler;
    }

    void FaceTarget(float targetX)
    {
        if (targetX > transform.position.x && !isFacingRight) Flip();
        else if (targetX < transform.position.x && isFacingRight) Flip();
    }

    public void OnHurt(float stunTime)
    {
        isHurting = true;
        if (rb != null) rb.linearVelocity = Vector2.zero;
        if (anim != null) anim.SetBool("isRunning", false);
        StopAllCoroutines(); 
        CancelInvoke(nameof(RecoverFromHurt));
        Invoke(nameof(RecoverFromHurt), stunTime);
    }

    void RecoverFromHurt() { isHurting = false; }

    public void StopChase()
    {
        PlayAlertSound();
        this.enabled = false; 
        if (rb != null) rb.linearVelocity = Vector2.zero;
        if (anim != null) anim.SetBool("isRunning", false);
        StopAllCoroutines(); 
    }
    
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}