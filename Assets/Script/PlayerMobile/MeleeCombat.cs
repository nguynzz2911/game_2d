using UnityEngine;

public class MeleeCombat : PlayerCombatMobile
{
    [Header("Melee Specific Settings")]
    public Transform attackPoint;
    public float attackRange = 0.8f;
    public int baseDamage = 20;
    
    // [QUAN TRỌNG] Đã xóa biến 'enemyLayers' vì chúng ta chuyển sang dùng Tag

    [Header("Block Settings")]
    public float blockDuration = 2.0f; // Thời gian tồn tại của Skill 2 (Đỡ)

    // --- SKILL 1: ĐÁNH THƯỜNG ---
    public override void PerformSkill1()
    {
        animator.SetTrigger("Skill1");
        // Gọi hàm gây dam trễ 0.2s để khớp animation
        Invoke(nameof(DealDamageSkill1), 0.2f);
    }

    void DealDamageSkill1()
    {
        DetectAndDamage(baseDamage);
    }

    // --- SKILL 2: ĐỠ ĐÒN (BLOCK) ---
    public override void PerformSkill2()
    {
        // 1. Bật trạng thái đỡ
        isBlocking = true;
        Debug.Log("Melee: BẬT KHIÊN (Skill 2)!");

        // 2. Chạy Animation Đỡ (Dùng Bool để giữ trạng thái giơ khiên)
        animator.SetBool("isBlocking", true);

        // 3. Tự động tắt đỡ sau X giây
        CancelInvoke(nameof(StopBlocking)); 
        Invoke(nameof(StopBlocking), blockDuration);
    }

    // Hàm này được gọi tự động sau 2s
    void StopBlocking()
    {
        if (isBlocking)
        {
            isBlocking = false;
            animator.SetBool("isBlocking", false);
            Debug.Log("Melee: Hết thời gian đỡ.");
        }
    }

    // Hàm này gọi khi người chơi bấm đánh (Skill 1/3) để hủy đỡ ngay lập tức
    public override void StopBlockingImmediate()
    {
        base.StopBlockingImmediate(); // Set isBlocking = false
        animator.SetBool("isBlocking", false); // Tắt anim ngay
        CancelInvoke(nameof(StopBlocking)); // Hủy bộ đếm thời gian
    }

    // --- SKILL 3: ULTIMATE ---
    public override void PerformSkill3()
    {
        animator.SetTrigger("Skill2"); // Lưu ý: Bạn đang dùng Trigger Skill2 cho Ulti? Nếu đúng thì giữ nguyên.
        Debug.Log("Melee: Sử dụng Ulti (Skill 3)!");
        Invoke(nameof(DealDamageSkill3), 0.5f);
    }

    void DealDamageSkill3()
    {
        float oldRange = attackRange;
        attackRange *= 2; // Tăng tầm đánh cho Ulti
        DetectAndDamage(baseDamage * 3);
        attackRange = oldRange;
    }

    // --- HÀM GÂY DAM (ĐÃ SỬA: CHỈ DÙNG TAG, BỎ QUA LAYER) ---
    void DetectAndDamage(int damageAmount)
    {
        if (attackPoint == null) return;

        // 1. Quét tất cả mọi thứ (không dùng LayerMask nữa)
        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(attackPoint.position, attackRange);

        foreach (Collider2D enemy in hitEnemies)
        {
            // 2. Chỉ đánh nếu có Tag là "Enemy"
            if (enemy.CompareTag("Enemy"))
            {
                // 1. Trừ máu (Quái thường)
                EnemyHealth eHealth = enemy.GetComponent<EnemyHealth>();
                if (eHealth != null) eHealth.TakeDamage(damageAmount);

                // 2. Trừ máu (Boss - nếu có)
                BossHealths2 bHealth = enemy.GetComponent<BossHealths2>();
                if (bHealth != null) bHealth.TakeDamage(damageAmount);

                // --- BƯỚC 1: KIỂM TRA BOSS MỚI (BossController) ---
                BossController newBoss = enemy.GetComponent<BossController>();
                if (newBoss != null)
                {
                    newBoss.TakeDamage(damageAmount);
                }

                // 3. Gây hiệu ứng bị đánh (để quái khựng lại)
                EnemyChase chase = enemy.GetComponent<EnemyChase>();
                if (chase != null) chase.OnHurt(0.5f);

                Debug.Log($"Đã chém trúng: {enemy.name}");
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }
}