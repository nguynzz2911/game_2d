using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class PlayerCombatMobile : MonoBehaviour
{
    [Header("Health & UI")]
    public int maxHealth = 200;
    protected int currentHealth;
    public Slider healthSlider;
    protected Animator animator;
    protected bool isDead = false;

    public bool isBlocking = false;

    [Header("Skill Cooldowns")]
    public float skill1Cooldown = 0.5f;
    public float skill2Cooldown = 2.0f;
    public float skill3Cooldown = 2.0f;

    protected float nextSkill1Time = 0f;
    protected float nextSkill2Time = 0f;
    protected float nextSkill3Time = 0f;

    // --- HỆ THỐNG ÂM THANH ---
    [Header("Audio Settings")]
    public AudioSource audioSource;

    [Header("SFX Clips")]
    public AudioClip skill1SFX; // Tiếng Skill 1 (Chém)
    public AudioClip skill2SFX; // Tiếng Skill 2 (Giơ khiên)
    public AudioClip skill3SFX; // Tiếng Skill 3 (Ulti)
    public AudioClip hurtSFX;   // Tiếng kêu đau
    public AudioClip dieSFX;    // Tiếng chết
    // -------------------------------

    protected virtual void Start()
    {
        animator = GetComponent<Animator>();

        // Tự tìm AudioSource nếu chưa kéo vào
        if (audioSource == null) audioSource = GetComponent<AudioSource>();

        if (GameManager.instance != null && GameManager.instance.currentUser != null)
        {
            int savedHealth = GameManager.instance.currentUser.currentHealth;
            // Debug.Log("save heatth " + savedHealth);

            if (savedHealth <= 0) currentHealth = maxHealth;
            else currentHealth = savedHealth;
        }
        else
        {
            currentHealth = maxHealth;
        }

        SetupHealthUI();
    }

    void SetupHealthUI()
    {
        if (healthSlider == null)
        {
            GameObject existingHealthBar = GameObject.Find("HealthBar");
            if (existingHealthBar != null) healthSlider = existingHealthBar.GetComponent<Slider>();
        }
        if (healthSlider != null)
        {
            healthSlider.maxValue = maxHealth;
            healthSlider.value = currentHealth;
        }
    }

    // --- INPUT BUTTONS (GẮN VÀO NÚT TRÊN MÀN HÌNH) ---
    
    // Nút Skill 1
    public void OnButtonSkill1()
    {
        if (Time.time >= nextSkill1Time)
        {
            if (isBlocking) StopBlockingImmediate();

            // [MỚI] Phát âm thanh Skill 1
            PlaySoundEffect(skill1SFX);

            PerformSkill1();
            nextSkill1Time = Time.time + skill1Cooldown;
        }
    }

    // Nút Skill 2
    public void OnButtonSkill2()
    {
        if (Time.time >= nextSkill2Time)
        {
            // [MỚI] Phát âm thanh Skill 2 (Tiếng giơ khiên)
            

            PerformSkill2();
            nextSkill2Time = Time.time + skill2Cooldown;
        }
    }

    // Nút Skill 3
    public void OnButtonSkill3()
    {
        if (Time.time >= nextSkill3Time)
        {
            if (isBlocking) StopBlockingImmediate();

            // [MỚI] Phát âm thanh Skill 3
            PlaySoundEffect(skill3SFX);

            PerformSkill3();
            nextSkill3Time = Time.time + skill3Cooldown;
        }
    }

    // Các hàm ảo để con ghi đè
    public virtual void PerformSkill1() { }
    public virtual void PerformSkill2() { }
    public virtual void PerformSkill3() { }

    public virtual void StopBlockingImmediate() { isBlocking = false; }

    public void TakeDamage(int damage)
    {
        if (isDead) return;

        if (isBlocking)
        {
            Debug.Log("Đã ĐỠ ĐÒN thành công!");
            animator.SetTrigger("BlockHit");
            PlaySoundEffect(skill2SFX);
            return; 
        }

        if (GameManager.instance != null && GameManager.instance.currentUser != null)
        {
            var userData = GameManager.instance.currentUser;
            userData.currentHealth -= damage;

            if (userData.currentHealth < 0) userData.currentHealth = 0;

            CharacterInfoUI ui = FindFirstObjectByType<CharacterInfoUI>();
            if (ui != null)
            {
                ui.UpdateUI();
            }

            if (userData.currentHealth <= 0)
            {
                Die();
                return; 
            }
        }
        else
        {
            currentHealth -= damage;
            if (healthSlider != null) healthSlider.value = currentHealth;
            if (currentHealth <= 0) { Die(); return; }
        }

        animator.SetTrigger("Hurt");

        PlaySoundEffect(hurtSFX);
    }

    protected virtual void Die()
    {
        animator.SetTrigger("Die");
        PlaySoundEffect(dieSFX);

        this.enabled = false;
      Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero; 
            
            rb.bodyType = RigidbodyType2D.Kinematic; 
        }
        if (GameManager.instance != null)
        {
            GameManager.instance.HandlePlayerDeath();
        }
        Destroy(gameObject, 2f);
    }

    protected void PlaySoundEffect(AudioClip clip)
    {
        if (audioSource != null && clip != null)
        {
            audioSource.pitch = Random.Range(0.9f, 1.1f);
            audioSource.PlayOneShot(clip);
        }
    }

    public void Heal(int amount)
    {
        currentHealth += amount;

        if (currentHealth > maxHealth)
        {
            currentHealth = maxHealth;
        }
        if (healthSlider != null)
        {
            healthSlider.value = currentHealth;
        }
        if (GameManager.instance != null)
        {
            GameManager.instance.UpdateHealth(currentHealth);
        }
        else
        {
            Debug.LogWarning("⚠️ Cảnh báo: Không tìm thấy GameManager! Máu chưa được lưu vào data.");
        }

        Debug.Log($"💖 Player hồi {amount} HP. Máu hiện tại: {currentHealth}/{maxHealth}");
    }
}