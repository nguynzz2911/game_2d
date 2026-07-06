using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class BossHealths2 : MonoBehaviour
{
    [Header("Health Settings")]
    public int maxHealth = 500;
    private int currentHealth;

    [Header("Component References")]
    [SerializeField] private Animator anim;
    [SerializeField] private SpriteRenderer spriteRenderer; // <-- MỚI: Dùng để điều khiển màu Sprite


    [Header("UI Health Bar")]
    public Slider healthSlider;
    public GameObject healthCanvas;

    [Header("Item Drop Settings")]
    public GameObject dropItem;
    public float dropChance = 1f;
[Header("Death Settings")]
public float finalYOffset = 1f; // <-- MỚI: Độ cao cuối cùng so với vị trí đứng ban đầu
// ... (các biến khác)
    // --- CÀI ĐẶT NHẤP NHÁY ---
    [Header("Flicker Settings")]
    public Color hitColor = Color.red;     // Màu khi Boss bị chém
    public float flickerDuration = 0.1f;   // Thời gian 1 lần nháy (s)
    public int flickerCount = 3;           // Số lần nhấp nháy

    private BossAIs2 bossAI;

    [Header("Scene Transition")]
    public string StartScene;   // Tên scene muốn chuyển
    public float delayToNextScene = 5f;

    private IEnumerator LoadNextSceneAfterDelay()
    {
        yield return new WaitForSeconds(delayToNextScene);
        SceneManager.LoadScene(StartScene);
    }

    void Start()
    {
        currentHealth = maxHealth;
        
        // Cố gắng tìm lại nếu chưa được gán thủ công
        if (anim == null) anim = GetComponent<Animator>();
        if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>(); // <-- MỚI
        
        bossAI = GetComponent<BossAIs2>();

        if (healthSlider != null)
        {
            healthSlider.maxValue = maxHealth;
            healthSlider.value = currentHealth;
        }
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        Debug.Log(name + " bị mất " + damage + " máu, còn lại " + currentHealth);
        
        if (anim != null) anim.SetTrigger("Hurt");

        // <-- MỚI: KÍCH HOẠT HIỆU ỨNG NHẤP NHÁY
        // Kiểm tra activeInHierarchy để đảm bảo Coroutine có thể chạy
        if (gameObject.activeInHierarchy) 
        {
            // Ngừng Coroutine cũ nếu đang chạy để tránh lỗi
            StopCoroutine(FlickerEffect()); 
            StartCoroutine(FlickerEffect());
        }

        if (healthSlider != null)
        {
            healthSlider.value = currentHealth;
        }



        if (currentHealth <= 0)
        {
            Die();
        }
    }
    
    // --- HÀM MỚI: HIỆU ỨNG NHẤP NHÁY ---
    private IEnumerator FlickerEffect()
    {
        if (spriteRenderer == null) yield break;

        Color originalColor = spriteRenderer.color;

        for (int i = 0; i < flickerCount; i++)
        {
            // Nháy 1: Chuyển sang màu bị đánh (Đỏ)
            spriteRenderer.color = hitColor;
            yield return new WaitForSeconds(flickerDuration);

            // Nháy 2: Quay về màu gốc
            spriteRenderer.color = originalColor;
            yield return new WaitForSeconds(flickerDuration);
        }

        // Đảm bảo Sprite trở lại màu gốc sau khi kết thúc Coroutine
        spriteRenderer.color = originalColor;
    }



    void Die()
{
    Debug.Log(name + " đã bị tiêu diệt! (Hiệu ứng Nảy lên rồi Rơi)");
    
    // Tắt Canvas máu
    if (healthCanvas != null) healthCanvas.SetActive(false);

    // Tắt Collider để Player không bị chặn
    Collider2D col = GetComponent<Collider2D>();
    if (col != null) col.enabled = false;

    // Tắt AI và script này
    BossAIs2 bossAI = GetComponent<BossAIs2>(); 
    if (bossAI != null) bossAI.enabled = false; 
    this.enabled = false;

    TryDropItem();

    // Kích hoạt animation chết
    if (anim != null) anim.SetTrigger("Dead");
    
    // Bắt đầu hiệu ứng Nảy lên rồi Rơi
    StartCoroutine(DieAndFall());
        StartCoroutine(LoadNextSceneAfterDelay());
    }
private IEnumerator DieAndFall()
{
    // Cài đặt hiệu ứng (có thể điều chỉnh trong Inspector)
    float jumpHeight = 1.0f;  // Chiều cao nảy lên so với vị trí ban đầu
    float jumpDuration = 0.3f; 
    float fallDuration = 0.5f; 

    Vector3 originalPosition = transform.position;
    
    // *** ĐIỀU CHỈNH CHÍNH Ở ĐÂY ***
    // Vị trí cuối cùng Boss sẽ dừng lại, cao hơn vị trí ban đầu
    Vector3 finalFallPosition = originalPosition + Vector3.up * finalYOffset;
    
    // Vị trí đỉnh nhảy (cao hơn vị trí ban đầu một khoảng jumpHeight)
    Vector3 peakPosition = originalPosition + Vector3.up * jumpHeight; 
    
    // Cần Rigidbody để hoạt động
    Rigidbody2D bossRb = GetComponent<Rigidbody2D>();
    if (bossRb != null)
    {
            bossRb.bodyType = RigidbodyType2D.Kinematic;
            bossRb.linearVelocity = Vector2.zero;
    }

    float timeElapsed = 0f;
    
    // === GIAI ĐOẠN 1: Nảy lên (Jump) ===
    while (timeElapsed < jumpDuration)
    {
        // Di chuyển từ vị trí cũ đến đỉnh nhảy
        transform.position = Vector3.Lerp(originalPosition, peakPosition, timeElapsed / jumpDuration);
        timeElapsed += Time.deltaTime;
        yield return null;
    }
    transform.position = peakPosition; 
    
    yield return new WaitForSeconds(0.1f); // Dừng ngắn ở trên không

    // === GIAI ĐOẠN 2: Rơi xuống (Fall) ===
    timeElapsed = 0f;

    // Rơi từ PeakPosition xuống FinalFallPosition (vị trí cao hơn)
    while (timeElapsed < fallDuration)
    {
        // Di chuyển từ đỉnh nhảy xuống vị trí nghỉ cuối cùng
        transform.position = Vector3.Lerp(peakPosition, finalFallPosition, timeElapsed / fallDuration);
        timeElapsed += Time.deltaTime;
        yield return null;
    }
    // Đảm bảo Boss kết thúc ở vị trí mục tiêu mới
    transform.position = finalFallPosition;

    // Chờ Animation Dead kết thúc
    yield return new WaitForSeconds(1.5f); 

    
}

    private IEnumerator DieAndTransitionToIdle0()
    {
        if (anim != null) anim.SetTrigger("Dead");
        yield return new WaitForSeconds(2.0f);
        this.enabled = false;
    }

    private void TryDropItem()
    {
        if (dropItem == null) return;

        if (Random.value <= dropChance)
        {
            GameObject item = Instantiate(dropItem, transform.position, Quaternion.identity);

            Rigidbody2D rb = item.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                float jumpForce = Random.Range(2.5f, 4f);
                float sideForce = Random.Range(-1.5f, 1.5f);
                rb.AddForce(new Vector2(sideForce, jumpForce), ForceMode2D.Impulse);
            }
        }
    }
}