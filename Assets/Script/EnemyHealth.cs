using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class EnemyHealth : MonoBehaviour
{
    [Header("Health Settings")]
    public int maxHealth = 100;
    private int currentHealth;
    private Animator anim;

    [Header("UI Health Bar")] // <--- 2. BIẾN THANH MÁU
    public Slider healthSlider; 
    public GameObject healthCanvas;

    [Header("Item Drop Settings")]
    public GameObject dropItem;        // Prefab item (có thể để trống)
    public float dropChance = 1f;      // Tỉ lệ rơi (0 = không bao giờ, 1 = 100%)

    void Start()
    {
        currentHealth = maxHealth;
        anim = GetComponent<Animator>();

        if (healthSlider != null)
        {
            healthSlider.maxValue = maxHealth;
            healthSlider.value = currentHealth;
            // Tùy chọn: Ẩn thanh máu khi mới vào game (để Enemy bị đánh mới hiện)
            // if(healthCanvas != null) healthCanvas.SetActive(false); 
        }
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        Debug.Log(name + " bị mất " + damage + " máu, còn lại " + currentHealth);
        anim.SetTrigger("Hurt");
        // --- [MỚI] BÁO CHO AI BIẾT LÀ BỊ ĐAU ---
        EnemyChase chaseScript = GetComponent<EnemyChase>();
        if (chaseScript != null)
        {
            chaseScript.OnHurt(0.05f); 
        }
        if (healthSlider != null)
        {
            // Nếu bạn muốn bị đánh mới hiện máu thì bỏ comment dòng dưới:
            // if(healthCanvas != null) healthCanvas.SetActive(true);

            healthSlider.value = currentHealth;
        }
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        Debug.Log(name + " đã bị tiêu diệt!");
        if (healthCanvas != null) healthCanvas.SetActive(false);
        // Tắt va chạm & script
        GetComponent<Collider2D>().enabled = false;

        // --- [MỚI] BÁO CHO AI BIẾT LÀ ĐÃ CHẾT ---
        EnemyChase chaseScript = GetComponent<EnemyChase>();
        if (chaseScript != null)
        {
            chaseScript.StopChase(); // Gọi hàm dừng chúng ta vừa viết
        }
        
        this.enabled = false;

        // Thử rơi item
        TryDropItem();

        // Hiệu ứng chết
        StartCoroutine(DieAndFall());
    }

    private void TryDropItem()
    {
        if (dropItem == null) return;

        if (Random.value <= dropChance)
        {
            GameObject item = Instantiate(dropItem, transform.position, Quaternion.identity);

            // Thêm hiệu ứng nảy lên sau khi xuất hiện
            Rigidbody2D rb = item.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                Debug.Log("titkak");
                float jumpForce = Random.Range(2.5f, 4f);           // Lực nhảy lên
                float sideForce = Random.Range(-1.5f, 1.5f);        // Lực lệch trái/phải
                rb.AddForce(new Vector2(sideForce, jumpForce), ForceMode2D.Impulse);
            }
        }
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
        Vector3 fallTargetPosition = originalPosition - Vector3.up * 0.5f;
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
