using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class PlayerCombat : MonoBehaviour
{
    // --- 1. HỆ THỐNG MÁU ---
    public int maxHealth = 200;
    private int currentHealth;

    // --- 2. THAM CHIẾU ---
    private Animator animator;

    // --- 3. CÀI ĐẶT TẤN CÔNG ---
    [Header("Attack Settings")]
    public Transform attackPoint;      
    public float attackRange = 0.5f;   
    public int attackDamage = 40;
    [Header("Targeting")] // <-- THÊM LAYER MASK
    public LayerMask enemyLayer;
    // --- 4. HỆ THỐNG SKILL ---
    [Header("Skill Cooldowns")]
    public float skill1Cooldown = 1f;
    public float skill2Cooldown = 1.5f;

    private float nextSkill1Time = 0f;
    private float nextSkill2Time = 0f;
    private bool isBlocking = false;

    [Header("UI Máu")]
    public Slider healthSlider;
    public GameObject uiPrefab;

    [Header("Audio Settings")]
    public AudioSource audioSource; // Kéo AudioSource vào đây
    public AudioClip skill1SFX;     // Kéo file âm thanh Skill 1 vào đây
    public AudioClip skill2SFX;
    public AudioClip hurtSFX;    // [MỚI] Tiếng kêu đau khi bị đánh
    public AudioClip dieSFX;
    public AudioClip blockSFX;

    void Start()
    {
        animator = GetComponent<Animator>();
        currentHealth = maxHealth;

        if (healthSlider != null)
        {
            healthSlider.maxValue = maxHealth; // Đặt giá trị tối đa cho slider
            healthSlider.value = currentHealth; // Đặt máu hiện tại
        }

        // Tự động tìm AudioSource nếu chưa kéo vào
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }

        if (healthSlider == null)
        {
            // Tìm object tên là HealthBar (bên trong HUD_Canvas)
            GameObject existingHealthBar = GameObject.Find("HealthBar"); 
            if (existingHealthBar != null)
            {
                healthSlider = existingHealthBar.GetComponent<Slider>();
            }
        }

        // 2. Nếu tìm vẫn không thấy (Scene mới toanh), thì tự tạo ra từ Prefab
        if (healthSlider == null && uiPrefab != null)
        {
            // Tạo ra một cái Canvas mới từ bản vẽ
            GameObject newUI = Instantiate(uiPrefab);
            newUI.name = "HUD_Canvas"; // Đặt tên lại cho gọn

            // Tìm cái Slider bên trong cái UI vừa tạo
            // (Hàm GetComponentInChildren sẽ lục tìm trong con của nó)
            healthSlider = newUI.GetComponentInChildren<Slider>();
        }
        
    }

    void Update()
    {
        // --- ĐỠ ĐÒN ---
        if (Input.GetKeyDown(KeyCode.L))
        {
            isBlocking = true;
            animator.SetBool("isBlocking", true);
        }
        if (Input.GetKeyUp(KeyCode.L))
        {
            isBlocking = false;
            animator.SetBool("isBlocking", false);
        }

        if (isBlocking)
            return;

        // --- SKILL 1 ---
        if (Time.time >= nextSkill1Time && Input.GetKeyDown(KeyCode.J))
        {
            PerformSkill1();
            nextSkill1Time = Time.time + skill1Cooldown; 
        }

        // --- SKILL 2 ---
        if (Time.time >= nextSkill2Time && Input.GetKeyDown(KeyCode.K))
        {
            PerformSkill2();
            nextSkill2Time = Time.time + skill2Cooldown;
        }
    }

    // --- SKILL 1 ---
    void PerformSkill1()
    {
        animator.SetTrigger("Skill1"); 
        Debug.Log("TxT: Bắt đầu tung Skill 1");

        // --- DEBUG ÂM THANH ---
        if (audioSource == null)
        {
             Debug.LogError("TxT LỖI: AudioSource đang bị NULL (Chưa tìm thấy Component)!");
        }
        else if (skill1SFX == null)
        {
             Debug.LogError("TxT LỖI: Chưa kéo file âm thanh Skill 1 vào!");
        }
        else
        {
            Debug.Log("TxT: Đang phát âm thanh: " + skill1SFX.name);
            audioSource.pitch = Random.Range(0.9f, 1.1f);
            audioSource.PlayOneShot(skill1SFX);
        }
        // ----------------------

        Invoke(nameof(DoSkill1Damage), 0.25f);
    }

    // Gây sát thương thực sự
    // void DoSkill1Damage()
    // {
    //     Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(attackPoint.position, attackRange);

    //     foreach (Collider2D enemyCollider in hitEnemies)
    //     {
    //         if (enemyCollider.CompareTag("Enemy"))
    //         {
    //             Debug.Log("Đã chém trúng: " + enemyCollider.name);

    //             EnemyHealth enemyHealth = enemyCollider.GetComponent<EnemyHealth>();
    //             if (enemyHealth != null)
    //             {
    //                 enemyHealth.TakeDamage(attackDamage);
    //             }
                
    //             BossHealth bossHealth = enemyCollider.GetComponent<BossHealth>();
    //             if (bossHealth != null)
    //             {
    //                 bossHealth.TakeDamage(attackDamage);
    //             }
    //             BossHealths2 bossHealths2 = enemyCollider.GetComponent<BossHealths2>(); // <-- ĐÃ THÊM
    //             if (bossHealths2 != null)
    //             {
    //                 bossHealths2.TakeDamage(attackDamage); // <-- Gây sát thương cho Boss mới
    //             }
    //         }
    //         if (enemyCollider.CompareTag("Enemy"))
    //         {
    //             enemyCollider.GetComponent<EnemyFollowPlayer>().TakeHit();
    //         }
    //     }
    // }

    // Gây sát thương thực sự
    void DoSkill1Damage()
    {
        // Tạo một vòng tròn ảo tại vị trí tấn công để xem chạm vào ai
        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(attackPoint.position, attackRange);

        foreach (Collider2D enemyCollider in hitEnemies)
        {
            // Kiểm tra nếu vật thể bị đánh có tag là Enemy
            if (enemyCollider.CompareTag("Enemy"))
            {
                Debug.Log("Đã chém trúng: " + enemyCollider.name);

                // --- 1. XỬ LÝ MÁU (HEALTH) ---
                
                // Kiểm tra xem có phải quái thường không
                EnemyHealth enemyHealth = enemyCollider.GetComponent<EnemyHealth>();
                if (enemyHealth != null)
                {
                    enemyHealth.TakeDamage(attackDamage);
                }

                // Kiểm tra xem có phải Boss cũ không
                BossHealth bossHealth = enemyCollider.GetComponent<BossHealth>();
                if (bossHealth != null)
                {
                    bossHealth.TakeDamage(attackDamage);
                }

                // Kiểm tra xem có phải Boss mới (BossHealths2) không
                BossHealths2 bossHealths2 = enemyCollider.GetComponent<BossHealths2>();
                if (bossHealths2 != null)
                {
                    bossHealths2.TakeDamage(attackDamage);
                }

                // --- [MỚI] 4. BOSS TRIỆU HỒI (Mới tạo) ---
                BossController newBoss = enemyCollider.GetComponent<BossController>();
                if (newBoss != null)
                {
                    Debug.Log("Đánh trúng Boss Triệu Hồi!");
                    newBoss.TakeDamage(attackDamage);
                }

                // --- 2. XỬ LÝ HIỆU ỨNG BỊ ĐÁNH (MOVEMENT / KNOCKBACK) ---
                
                // SỬA LỖI Ở ĐÂY: Kiểm tra xem script EnemyFollowPlayer có tồn tại không trước khi gọi
                EnemyFollowPlayer moveScript = enemyCollider.GetComponent<EnemyFollowPlayer>();
                if (moveScript != null)
                {
                    moveScript.TakeHit();
                }
            }
        }
    }

    // --- SKILL 2 ---
    void PerformSkill2()
    {
        animator.SetTrigger("Skill2");
        Debug.Log("Tung Skill 2!");

        // --- PHÁT ÂM THANH SKILL 2 ---
        if (audioSource != null && skill2SFX != null)
        {
            audioSource.pitch = Random.Range(0.9f, 1.1f);
            audioSource.PlayOneShot(skill2SFX);
        }

        // TODO: Thêm logic cho skill 2
        Invoke(nameof(DoSkill2Damage), 0.4f);
    }

    void DoSkill2Damage()
    {
        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(attackPoint.position, attackRange);

        foreach (Collider2D enemyCollider in hitEnemies)
        {
            if (enemyCollider.CompareTag("Enemy"))
            {
                Debug.Log("Đã chém trúng: " + enemyCollider.name);

                EnemyHealth enemyHealth = enemyCollider.GetComponent<EnemyHealth>();
                if (enemyHealth != null)
                {
                    enemyHealth.TakeDamage(attackDamage + 10);
                }
                // --- [MỚI] 3. BOSS TRIỆU HỒI (Mới tạo) ---
                BossController newBoss = enemyCollider.GetComponent<BossController>();
                if (newBoss != null)
                {
                    newBoss.TakeDamage(attackDamage + 10);
                }
            }
            BossHealths2 bossHealths2 = enemyCollider.GetComponent<BossHealths2>(); // <-- ĐÃ THÊM
            if (bossHealths2 != null)
            {
                bossHealths2.TakeDamage(attackDamage + 10); // <-- Gây sát thương cho Boss mới
            }
        }
    }

    // --- HỖ TRỢ VẼ VÒNG CHÉM TRONG SCENE ---
    void OnDrawGizmosSelected()
    {
        if (attackPoint == null)
            return;

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }

    // --- HỆ THỐNG MÁU ---
    public void TakeDamage(int damage)
    {
        if (isBlocking)
        {
            if (audioSource != null && blockSFX != null)
            {
            // Reset pitch về bình thường để giọng kêu đau nghe rõ ràng
                audioSource.pitch = 1f; 
                audioSource.PlayOneShot(blockSFX);
            }
            Debug.Log("Đã đỡ đòn!");
            return;
        }

        // --- PHÁT ÂM THANH BỊ THƯƠNG ---
        if (audioSource != null && hurtSFX != null)
        {
            // Reset pitch về bình thường để giọng kêu đau nghe rõ ràng
            audioSource.pitch = 1f; 
            audioSource.PlayOneShot(hurtSFX);
        }

        currentHealth -= damage;
        Debug.Log("Player 1 mất " + damage + " máu, còn lại " + currentHealth);
        animator.SetTrigger("Hurt");
        if (healthSlider != null)
        {
            healthSlider.value = currentHealth; // Thanh máu tự tụt xuống
        }
        if (currentHealth <= 0)
        {
            currentHealth = 0;
            Die();
        }
    }

    void Die()
    {
        Debug.Log("Player 1 đã bị tiêu diệt!");
        animator.SetTrigger("Die");
        // --- PHÁT ÂM THANH CHẾT ---
        if (audioSource != null && dieSFX != null)
        {
            audioSource.pitch = 1f;
            audioSource.PlayOneShot(dieSFX);
        }
        GetComponent<PlayerMovement>().enabled = false;
        this.enabled = false; 
        StartCoroutine(DieAndFall());
    }

    private IEnumerator DieAndFall()
    {
        float jumpHeight = 0.5f;
        float jumpDuration = 0.3f; 
        Vector3 originalPosition = transform.position;
        Vector3 targetPosition = originalPosition + Vector3.up * jumpHeight;

        float timeElapsed = 0f;
        while (timeElapsed < jumpDuration)
        {
            transform.position = Vector3.Lerp(originalPosition, targetPosition, timeElapsed / jumpDuration);
            timeElapsed += Time.deltaTime;
            yield return null;
        }
        transform.position = targetPosition;
        yield return new WaitForSeconds(0.2f); 

        float fallDuration = 0.5f; 
        Vector3 fallTargetPosition = originalPosition- Vector3.up * 0.5f;
        timeElapsed = 0f;

        while (timeElapsed < fallDuration)
        {
            transform.position = Vector3.Lerp(targetPosition, fallTargetPosition, timeElapsed / fallDuration);
            timeElapsed += Time.deltaTime;
            yield return null;
        }
        transform.position = fallTargetPosition;
        GameOverUI gameOverUI = FindFirstObjectByType<GameOverUI>(FindObjectsInactive.Include);
        
        if (gameOverUI != null)
        {
            gameOverUI.ShowGameOver();
            Debug.Log("Đã gọi màn hình Game Over!");
        }
        else
        {
            Debug.LogWarning("Không tìm thấy GameOverUI trong Scene! Hãy chắc chắn bạn đã kéo Prefab Canvas vào.");
        }
        Destroy(gameObject);
    }

    public void Heal(int amount)
    {
        currentHealth += amount;
        if (currentHealth > maxHealth)
            currentHealth = maxHealth;

        if (healthSlider != null)
            healthSlider.value = currentHealth;

        Debug.Log("Player 1 hồi " + amount + " máu. Máu hiện tại: " + currentHealth);
    }

}
