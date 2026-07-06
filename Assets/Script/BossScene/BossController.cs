using UnityEngine;
using UnityEngine.UI; 
using System.Collections; 

public class BossController : MonoBehaviour
{
    [Header("--- 1. CHỈ SỐ CƠ BẢN ---")]
    public int maxHealth = 500;
    private int currentHealth;
    public float moveSpeed = 3f;
    public GameObject healthCanvas;
    
    [Header("--- 2. CẤU HÌNH ĐỘ CAO (Y) ---")]
    public float heightStage1 = 5f; // Cao nhất
    public float heightStage2 = 0f; // Thấp vừa
    public float heightStage3 = -3.5f; // Mặt đất

    [Header("--- 3. TRIỆU HỒI ---")]
    public GameObject skeletonPrefab;
    public Transform[] spawnPoints; 

    // --- [MỚI] CẤU HÌNH THỜI GIAN TRIỆU HỒI ---
    [Header("--- 4. THỜI GIAN CHỜ GIỮA CÁC ĐỢT (GIÂY) ---")]
    public float intervalStage1 = 30f; // Mặc định 30s
    public float intervalStage2 = 25f; // Mặc định 25s
    public float intervalStage3 = 20f; // Mặc định 20s
    // ------------------------------------------
    [Header("--- 5. NÉ PLAYER ---")]
    public float evadeDistance = 3.5f;   // Khoảng cách kích hoạt né
    public float leftWallX = -10.55f;         // Tọa độ tường trái
    public float rightWallX = 10.5f;         // Tọa độ tường phải

    [Header("--- 6. SỰ KIỆN SAU KHI CHẾT ---")]
    public GameObject objectCong;

    [Header("UI Health Bar")] // <--- 2. BIẾN THANH MÁU
    public Slider healthSlider;

    
    // Biến nội bộ quản lý
    private int currentStage = 1;
    private int wavesSpawnedInStage = 0; 
    private float summonTimer = 0f;
    private float currentInterval = 30f; 
    private bool isSummoningFinished = false; 

    private Transform playerTransform;
    private bool isFacingRight = false; 
    private Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();
        currentHealth = maxHealth;
        
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null) playerTransform = playerObj.transform;

        Vector3 startPos = transform.position;
        startPos.y = heightStage1;
        transform.position = startPos;

        // Reset bộ đếm
        currentStage = 1;
        
        // [SỬA] Lấy thời gian từ biến public
        currentInterval = intervalStage1;

        // Để summonTimer cao hơn interval để boss summon ngay khi vừa vào game
        summonTimer = 100f; 
        
        // <--- 3. CÀI ĐẶT UI BAN ĐẦU --->
        if (healthSlider != null)
        {
            healthSlider.maxValue = maxHealth;
            healthSlider.value = currentHealth;
            // Tùy chọn: Ẩn thanh máu khi mới vào game (để Enemy bị đánh mới hiện)
            if(healthCanvas != null) healthCanvas.SetActive(false); 
        }
    }

    void Update()
    {
        if (playerTransform == null)
        {
            // Nếu chưa có Player, thử tìm lại
            FindPlayer();
            
            // Nếu tìm xong vẫn null thì dừng frame này tại đây, không làm gì cả
            if (playerTransform == null) return; 
        }
        // 1. XỬ LÝ DI CHUYỂN (Chỉ chạy khi có Player để né)
        if (playerTransform != null)
        {
            HandleMovement();
        }

        // 2. XỬ LÝ TRIỆU HỒI
        if (!isSummoningFinished)
        {
            HandleSummoningLogic();
        }
    }

    // void HandleMovement()
    // {
    //     float targetY = transform.position.y;
    //     switch (currentStage)
    //     {
    //         case 1: targetY = heightStage1; break;
    //         case 2: targetY = heightStage2; break;
    //         case 3: targetY = heightStage3; break;
    //     }

    //     // Nếu chưa tìm thấy player thì không di chuyển ngang
    //     if (playerTransform == null) return;

    //     float directionX = (transform.position.x > playerTransform.position.x) ? 1f : -1f;

    //     Vector3 targetPosition = new Vector3(transform.position.x + directionX * moveSpeed * Time.deltaTime, targetY, 0);
    //     float smoothY = Mathf.Lerp(transform.position.y, targetY, Time.deltaTime * 2f);
    //     targetPosition.y = smoothY;

    //     transform.position = targetPosition;

    //     if (directionX > 0 && !isFacingRight) Flip();
    //     else if (directionX < 0 && isFacingRight) Flip();
    // }

    void HandleMovement()
    {
        float targetY = transform.position.y;
        switch (currentStage)
        {
            case 1: targetY = heightStage1; break;
            case 2: targetY = heightStage2; break;
            case 3: targetY = heightStage3; break;
        }

        if (playerTransform == null) return;

        float distanceToPlayer = Vector2.Distance(transform.position, playerTransform.position);

        float targetX = transform.position.x;

        // --- PLAYER VÀO GẦN → BAY VỀ TƯỜNG ĐỐI DIỆN ---
        if (distanceToPlayer <= evadeDistance)
        {
            // Nếu player đang bên trái → bay sang tường phải
            if (playerTransform.position.x < transform.position.x)
            {
                targetX = rightWallX;
            }
            // Nếu player đang bên phải → bay sang tường trái
            else
            {
                targetX = leftWallX;
            }
        }

        // Di chuyển mượt
        float newX = Mathf.MoveTowards(
            transform.position.x,
            targetX,
            moveSpeed * Time.deltaTime
        );

        float newY = Mathf.Lerp(
            transform.position.y,
            targetY,
            Time.deltaTime * 2f
        );

        transform.position = new Vector3(newX, newY, 0);

        // Xoay mặt boss
        if (targetX > transform.position.x && !isFacingRight) Flip();
        else if (targetX < transform.position.x && isFacingRight) Flip();
    }
    
    void FindPlayer()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            playerTransform = playerObj.transform;
            Debug.Log("Boss: Đã phát hiện ra Player!"); // Báo tin vui
        }
    }


    void HandleSummoningLogic()
    {
        summonTimer += Time.deltaTime;

        if (summonTimer >= currentInterval)
        {
            StartCoroutine(SummonSkeletons());
            summonTimer = 0f; 
        }
    }

    IEnumerator SummonSkeletons()
    {
        if (animator != null)
        {
            animator.SetTrigger("CastSkill2");
        }
        
        yield return new WaitForSeconds(1.5f);

        Debug.Log($"Boss: Triệu hồi lượt {wavesSpawnedInStage + 1} - Giai đoạn {currentStage}");

        foreach (Transform point in spawnPoints)
        {
            if (point != null && skeletonPrefab != null)
            {
                Instantiate(skeletonPrefab, point.position, Quaternion.identity);
            }
        }

        wavesSpawnedInStage++; 
        CheckStageProgression(); 
    }

    void CheckStageProgression()
    {
        if (currentStage == 1)
        {
            if (wavesSpawnedInStage >= 4) ChangeStage(2);
        }
        else if (currentStage == 2)
        {
            if (wavesSpawnedInStage >= 4) ChangeStage(3);
        }
        else if (currentStage == 3)
        {
            if (wavesSpawnedInStage >= 5)
            {
                Debug.Log("Boss: Đã hết lính, ngừng triệu hồi!");
                isSummoningFinished = true;
            }
        }
    }

    void ChangeStage(int newStage)
    {
        currentStage = newStage;
        wavesSpawnedInStage = 0; 
        summonTimer = 0f; 

        if (newStage == 2)
        {
            // [SỬA] Lấy thời gian từ biến public
            currentInterval = intervalStage2; 
            Debug.Log("Boss: CHUYỂN SANG GIAI ĐOẠN 2");
        }
        else if (newStage == 3)
        {
            // [SỬA] Lấy thời gian từ biến public
            currentInterval = intervalStage3;
            Debug.Log("Boss: CHUYỂN SANG GIAI ĐOẠN 3");
        }
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        Debug.Log("Boss HP: " + currentHealth);
        // <--- 4. CẬP NHẬT UI KHI MẤT MÁU --->
        if (healthSlider != null)
        {
            // Nếu bạn muốn bị đánh mới hiện máu thì bỏ comment dòng dưới:
            if(healthCanvas != null) healthCanvas.SetActive(true);

            healthSlider.value = currentHealth;
        }
        animator.SetTrigger("Hurt");
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        if (healthCanvas != null)
            healthCanvas.SetActive(false);
            
        // --- [THÊM MỚI] KÍCH HOẠT CỔNG ---
        if (objectCong != null)
        {
            objectCong.SetActive(true);
            Debug.Log("Cổng đã mở!");
        }
        else
        {
            Debug.LogWarning("Chưa gán object 'Cong' vào BossController!");
        }
        Debug.Log("Boss đã bị tiêu diệt!");
        Destroy(gameObject);
    }

    void Flip()
    {
        isFacingRight = !isFacingRight;
        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }
}