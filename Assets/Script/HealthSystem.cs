using UnityEngine;

// Đảm bảo nhân vật có Collider và Rigidbody để va chạm hoạt động
[RequireComponent(typeof(Collider2D))]
[RequireComponent(typeof(Rigidbody2D))]
public class HealthSystem : MonoBehaviour
{
    [Header("Cài đặt Máu")]
    public int maxHealth = 3;
    private int currentHealth;

    private const string BULLET_LAYER_NAME = "Bullet";
    private const string HAZARD_LAYER_NAME = "Hazard"; // Thêm layer Hazard

    void Start()
    {
        currentHealth = maxHealth;
        Debug.Log($"Nhân vật {gameObject.name} khởi tạo với máu: {currentHealth}");
    }

    // Chúng ta sẽ chỉ sử dụng OnTriggerEnter2D vì cả Đạn và Gai đều nên là Trigger.

    // Hàm này được gọi khi một Trigger Collider khác chạm vào Collider của nhân vật
    private void OnTriggerEnter2D(Collider2D other)
    {
        int otherLayer = other.gameObject.layer;
        Debug.Log($"Nhân vật {gameObject.name} khởi tạo với máu: {currentHealth}");

        // 1. Kiểm tra va chạm với GAI (Chết ngay lập tức)
        if (otherLayer == LayerMask.NameToLayer(HAZARD_LAYER_NAME))
        {
            // Bỏ qua hàm TakeDamage, gọi thẳng Die() để nhân vật chết luôn
            
            return; // Dừng xử lý
        }

        // 2. Kiểm tra va chạm với ĐẠN (Mất máu và xóa đạn)
        if (otherLayer == LayerMask.NameToLayer(BULLET_LAYER_NAME))
        {
            TakeDamage(1); // Hoặc TakeDamage(maxHealth) để chết 1 hit

            // Phải xóa đạn sau khi va chạm 
            Destroy(other.gameObject);
        }

        if (other.CompareTag("Enemy"))
        {
            other.GetComponent<EnemyFollowPlayer>().TakeHit();
        }
    }

    /*
     * LƯU Ý: Đã xóa hàm OnCollisionEnter2D để tập trung vào Trigger
     */


    // Logic nhận sát thương (vẫn giữ để dùng cho đạn)
    public void TakeDamage(int damageAmount)
    {
        currentHealth -= damageAmount;
        Debug.Log($"Nhận sát thương! Máu còn lại: {currentHealth}");

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    // Logic Nhân vật Chết
    private void Die()
    {
        Debug.Log($"Nhân vật {gameObject.name} đã chết!");

        // Thêm hiệu ứng, âm thanh chết ở đây
        // ...

        // Vô hiệu hóa hoặc xóa đối tượng nhân vật
        gameObject.SetActive(false);

        // Hoặc SceneManager.LoadScene("GameOverScene");
    }
}