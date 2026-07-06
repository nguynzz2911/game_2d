using UnityEngine;
using System.Collections;

public class Player2Combat : MonoBehaviour
{
    // (Tất cả các biến của bạn ở trên... không thay đổi)
    // --- 1. HỆ THỐNG MÁU ---
    public int maxHealth = 100;
    private int currentHealth;

    // --- 2. THAM CHIẾU ---
    private Animator animator;

    // --- 3. THIẾT LẬP BẮN ĐẠN ---
    [Header("Shooting Setup")]
    public Transform firePoint;
    public GameObject bullet1Prefab;
    public GameObject bullet2Prefab;
    public GameObject bullet3Prefab;
    
    // --- 4. THỜI GIAN DELAY BẮN ---
    [Header("Shooting Delays")]
    public float skill1ShootDelay = 0.35f;
    public float skill2ShootDelay = 1.35f;
    public float skill3ShootDelay = 2.0f; 

    // --- 5. HỆ THỐNG SKILL ---
    [Header("Skill Cooldowns")]
    public float skill1Cooldown = 1f;
    public float skill2Cooldown = 2f;
    public float skill3Cooldown = 10f;

    private float nextSkill1Time = 0f;
    private float nextSkill2Time = 0f;
    private float nextSkill3Time = 0f;


    // Hàm Start() (Không thay đổi)
    void Start()
    {
        animator = GetComponent<Animator>(); 
        currentHealth = maxHealth;
    }

    // Hàm Update() (Không thay đổi)
    void Update()
    {
        if (Time.time >= nextSkill1Time && Input.GetKeyDown(KeyCode.Keypad4))
        {
            PerformSkill1();
            nextSkill1Time = Time.time + skill1Cooldown; 
        }

        if (Time.time >= nextSkill2Time && Input.GetKeyDown(KeyCode.Keypad5))
        {
            PerformSkill2();
            nextSkill2Time = Time.time + skill2Cooldown;
        }
        
        if (Time.time >= nextSkill3Time && Input.GetKeyDown(KeyCode.Keypad6))
        {
            PerformSkill3();
            nextSkill3Time = Time.time + skill3Cooldown;
        }
    }

    // --- CÁC HÀM THỰC THI SKILL --- (Không thay đổi)
    
    void PerformSkill1()
    {
        animator.SetTrigger("Skill1"); 
        Debug.Log("Player 2 Tung Skill 1! (Phím 4)");
        StartCoroutine(ShootBullet(bullet1Prefab, skill1ShootDelay));
    }

    void PerformSkill2()
    {
        animator.SetTrigger("Skill2");
        Debug.Log("Player 2 Tung Skill 2! (Phím 5)");
        StartCoroutine(ShootBullet(bullet2Prefab, skill2ShootDelay));
    }

    void PerformSkill3() 
    {
        animator.SetTrigger("Skill3");
        Debug.Log("Player 2 Tung Skill 3! (Phím 6)");
        StartCoroutine(ShootBullet(bullet3Prefab, skill3ShootDelay));
    }

    // --- HÀM COROUTINE (ĐÃ SỬA LỖI LOGIC) ---
    IEnumerator ShootBullet(GameObject bulletPrefab, float delay)
    {
        // 1. Chờ theo thời gian delay
        yield return new WaitForSeconds(delay);

        // --- ĐOẠN CODE SỬA LỖI ---
        
        // 2. Lấy góc quay của nòng súng (thường là 0,0,0)
        Quaternion bulletRotation = firePoint.rotation;

        // 3. Kiểm tra xem Player (GameObject chứa script này) có đang bị lật không
        // (transform.localScale.x sẽ là -1 nếu đang quay trái)
        if (transform.localScale.x < 0)
        {
            // Nếu đang quay trái, xoay viên đạn 180 độ
            bulletRotation *= Quaternion.Euler(0, 180f, 0);
        }
        // --- KẾT THÚC SỬA LỖI ---


        // 4. Bắn đạn với góc quay đã được điều chỉnh
        if (bulletPrefab != null && firePoint != null)
        {
            // Dùng "bulletRotation" đã được tính toán
            Instantiate(bulletPrefab, firePoint.position, bulletRotation);
        }
        else
        {
            Debug.LogWarning("Chưa gán Bullet Prefab hoặc FirePoint!");
        }
    }


    // --- CÁC HÀM XỬ LÝ MÁU --- (Không thay đổi)
    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        Debug.Log("Player 2 mất " + damage + " máu, còn lại " + currentHealth);
        animator.SetTrigger("Hurt");

        if (currentHealth <= 0)
        {
            currentHealth = 0;
            Die();
        }
    }

    void Die()
    {
        Debug.Log("Player 2 đã bị tiêu diệt!");
        animator.SetTrigger("Die");
        GetComponent<Player2Movement>().enabled = false;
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

        Destroy(gameObject);
    }
}