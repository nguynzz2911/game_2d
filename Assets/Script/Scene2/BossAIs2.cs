using UnityEngine;
using System.Collections;
using UnityEngine.AI; // Dùng cho NavMesh Agent

public class BossAIs2 : MonoBehaviour
{
    // Cải tiến State Machine: Thêm AttackRecovery để tách Animation và Cooldown
    private enum BossState { Idle, Chase, MeleeAttack, RangedAttack, AttackRecovery } 

    [Header("Component References")]
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private Animator anim;
    [SerializeField] private NavMeshAgent navAgent; // NavMesh Agent Mới

    [Header("Movement")]
    public float moveSpeed = 3f;
  

    [Header("Combat Settings")]
    public float detectionRange = 10f;
    public float meleeAttackRange = 2f;
    public float rangedAttackRange = 6f;
    public float attackDelay = 2.5f;
    private float nextAttackTime = 0f;

    [Header("Melee Attack")]
    public int meleeDamage = 10;
    public float meleeAttackDelay = 0.4f;

    [Header("Ranged Attack")]
    public GameObject waveProjectilePrefab;
    public float projectileSpeed = 10f;
    public int rangedDamage = 5;

    public float rangedStartAttackDelay = 0.5f;
    public float rangedShootDelay = 0.3f;

    [Header("References")]
    public LayerMask playerLayer;
    public Transform meleeAttackPoint;
    public Transform rangedAttackPoint;

    private BossState currentState = BossState.Idle;
    private Transform targetPlayer;
    private bool isFacingRight = true;


    void Start()
    {
        if (rb == null) rb = GetComponent<Rigidbody2D>();
        if (anim == null) anim = GetComponent<Animator>();

        if (rb == null || anim == null)
        {
            Debug.LogError(name + " cần Rigidbody2D và Animator component.");
            enabled = false;
            return;
        }

        navAgent = GetComponent<NavMeshAgent>(); // Lấy NavMesh Agent
        if (navAgent == null)
        {
            Debug.LogError(name + " cần NavMeshAgent component. Hãy đảm bảo đã cài đặt gói AI Navigation.");
            enabled = false;
            return;
        }

        // Quan trọng: Thiết lập cho 2D Pathfinding
        navAgent.updateRotation = false; 
        navAgent.updateUpAxis = false;  
        navAgent.speed = moveSpeed;     

        GameObject playerObject = GameObject.FindGameObjectWithTag("Player");
        if (playerObject != null)
        {
            targetPlayer = playerObject.transform;
        }
        ChangeState(BossState.Idle);
    }



    void Update()
    {
        if (targetPlayer == null) { ChangeState(BossState.Idle); return; }

        float distanceToPlayer = Vector2.Distance(transform.position, targetPlayer.position);
        FaceTarget(targetPlayer.position.x);

        switch (currentState)
        {
            case BossState.Idle:
                if (distanceToPlayer <= detectionRange) { ChangeState(BossState.Chase); }
                break;

            case BossState.Chase:
                HandleChase(distanceToPlayer);
                break;

            case BossState.MeleeAttack:
            case BossState.RangedAttack:
                // Boss ở trạng thái Attack cho đến khi Animation Event (OnAttackEnd) gọi.
                break;
            
            case BossState.AttackRecovery: // Xử lý trạng thái chờ Cooldown
                if (Time.time >= nextAttackTime)
                {
                    ChangeState(BossState.Chase); // Quay lại Chase để ra quyết định mới
                }
                break;
        }
    }

    void ChangeState(BossState newState)
    {
        if (currentState == newState) return;

        currentState = newState;
        Debug.Log("Boss State: " + currentState);

        // Khi không ở trạng thái Chase, Boss phải dừng di chuyển NavMesh.
        if (newState != BossState.Chase && navAgent.enabled)
        {
            navAgent.isStopped = true;
        }
        
        // Luôn đảm bảo Rigidbody không bị trôi do lực khi không Chase
        if (newState != BossState.Chase && rb != null)
        {
            rb.linearVelocity = Vector2.zero; // Dùng velocity thay vì linearVelocity cho 2D thông thường
            rb.angularVelocity = 0f;
        }
    }

    void HandleChase(float distanceToPlayer)
    {
        // Loại bỏ kiểm tra nextAttackTime ở đây, vì nó đã được xử lý trong AttackRecovery

        if (distanceToPlayer <= meleeAttackRange)
        {
            ChangeState(BossState.MeleeAttack);
            Attack(BossState.MeleeAttack);
        }
        else if (distanceToPlayer <= rangedAttackRange)
        {
            ChangeState(BossState.RangedAttack);
            Attack(BossState.RangedAttack);
        }
        else
        {
            // === LOGIC DI CHUYỂN BẰNG NAVMESH (AI CẢI TIẾN) ===
            float currentSpeed = moveSpeed;


            if (navAgent.enabled) 
            {
                navAgent.isStopped = false; // Cho phép NavMeshAgent di chuyển
                navAgent.speed = currentSpeed;
                navAgent.SetDestination(targetPlayer.position); // Tìm đường đến Player
            }
            
            // Logic di chuyển bằng rb.linearVelocity cũ đã bị loại bỏ
        }
    }

    void Attack(BossState attackType)
    {
        // Đặt thời gian cooldown cho lần tấn công tiếp theo
        nextAttackTime = Time.time + attackDelay;

        if (attackType == BossState.MeleeAttack)
        {
            // TẤN CÔNG GẦN: Sát thương được gọi bằng Animation Event OnMeleeHit()
            if (anim != null) anim.SetTrigger("Attack"); 
// GỌI COROUTINE MỚI!
StartCoroutine(PerformMeleeAttackWithDelay());
        }
        else if (attackType == BossState.RangedAttack)
        {
            // TẤN CÔNG XA: Kích hoạt Anticipate và Coroutine xử lý bắn
            if (anim != null) anim.SetTrigger("StartAttack");
            StartCoroutine(PerformRangedAttack());
        }
    }
IEnumerator PerformMeleeAttackWithDelay()
{
    // Chờ khoảng thời gian Animation Boss chạm mục tiêu (meleeAttackDelay = 0.4f)
    yield return new WaitForSeconds(meleeAttackDelay); 

    // Gây sát thương (sao chép logic từ OnMeleeHit cũ)
    if (meleeAttackPoint == null) yield break;

    Collider2D[] hitPlayers = Physics2D.OverlapCircleAll(meleeAttackPoint.position, meleeAttackRange, playerLayer);

    foreach (Collider2D player in hitPlayers)
    {
        //PlayerCombat playerHealth = player.GetComponent<PlayerCombat>();
        MeleeCombat playerHealth = player.GetComponent<MeleeCombat>();
            if (playerHealth != null)
        {
            playerHealth.TakeDamage(meleeDamage);
            Debug.Log("Boss Melee hit successful via Coroutine.");
        }
    }
}
    // --- HÀM GÂY SÁT THƯƠNG GẦN (ĐƯỢC GỌI BẰNG ANIMATION EVENT) ---
    public void OnMeleeHit()
    {
//return;
        // Hàm này sẽ luôn được gọi đúng lúc trong Animation, 
        // vì logic chuyển trạng thái không còn ngăn cản nó nữa.
        if (meleeAttackPoint == null) return;

        // Chỉ kiểm tra khi Boss đang ở trạng thái MeleeAttack
        if (currentState != BossState.MeleeAttack) return; 

        Collider2D[] hitPlayers = Physics2D.OverlapCircleAll(meleeAttackPoint.position, meleeAttackRange, playerLayer);

        foreach (Collider2D player in hitPlayers)
        {
            // Giả định PlayerCombat là script quản lý máu
            // Cần đảm bảo PlayerCombat tồn tại và có hàm TakeDamage(int)
            // LƯU Ý: Nếu PlayerCombat không nằm trên Collider đó, bạn phải tìm Parent/Child của nó.
         //   PlayerCombat playerHealth = player.GetComponent<PlayerCombat>();
            MeleeCombat playerHealth = player.GetComponent<MeleeCombat>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(meleeDamage);
                Debug.Log("Boss Melee hit successful: Player took " + meleeDamage + " damage.");
            }
            else
            {
                Debug.LogWarning("Cannot find PlayerCombat script on Player object: " + player.gameObject.name);
            }
        }
    }

    // --- HÀM KẾT THÚC ATTACK (ĐƯỢC GỌI BẰNG ANIMATION EVENT) ---
    public void OnAttackEnd()
    {
        // Sau khi Animation kết thúc (hoặc Recovery kết thúc), chuyển sang trạng thái chờ Cooldown.
        // Điều này đảm bảo Melee Attack luôn có đủ thời gian để Event OnMeleeHit được gọi.
        ChangeState(BossState.AttackRecovery);
        Debug.Log(name + ": Attack cycle finished. Entering Recovery.");
    }

    // --- COROUTINE TẤN CÔNG XA ---
    IEnumerator PerformRangedAttack()
    {
        // 1. Chờ hết StartAttack (Anticipate)
        yield return new WaitForSeconds(rangedStartAttackDelay);
        
        // 2. KÍCH HOẠT TRIGGER 'Attack' để chuyển sang Animation bắn chính
        if (anim != null) anim.SetTrigger("Attack");

        // 3. Chờ thời điểm bắn đạn 
        yield return new WaitForSeconds(rangedShootDelay); 

        if (waveProjectilePrefab != null && rangedAttackPoint != null)
        {
            int facingDirection = isFacingRight ? 1 : -1;
            
            GameObject projectile = Instantiate(waveProjectilePrefab, rangedAttackPoint.position, Quaternion.identity);

            ShockwaveProjectile shockwave = projectile.GetComponent<ShockwaveProjectile>();
            if (shockwave != null)
            {
                shockwave.Initialize(facingDirection, rangedDamage);
            }
        }

        // 4. Coroutine kết thúc. Animation Event OnAttackEnd() sẽ được gọi để chuyển sang Recovery.
        // yield return new WaitForSeconds(1.0f); // KHÔNG CẦN CHỜ Ở ĐÂY, để Animation Event quản lý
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
        Gizmos.color = Color.magenta;
        Gizmos.DrawWireSphere(transform.position, rangedAttackRange);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, meleeAttackRange);
        
        if (meleeAttackPoint != null)
        {
            Gizmos.color = Color.white;
            Gizmos.DrawWireSphere(meleeAttackPoint.position, meleeAttackRange);
        }
    }
}