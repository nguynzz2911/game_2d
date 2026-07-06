using UnityEngine;

public class Bullet : MonoBehaviour
{
    // --- BIẾN MỚI ---
    [Header("Cài Đặt Sát Thương")]
    // Đặt sát thương mặc định, bạn sẽ SỬA LẠI trong Prefab
    public int damage = 30; 

    [Header("Cài Đặt Cơ Bản")]
    public float speed = 10f;       // Tốc độ bay của đạn
    public float lifeTime = 0.5f;     // Đạn tự nổ sau (nếu bắn trượt)
    public GameObject hitEffectPrefab; // Prefab hiệu ứng nổ

    void Start()
    {
        // Gọi hàm "Explode" sau lifeTime (nếu bắn trượt)
        Invoke("Explode", lifeTime);
    }

    void Update()
    {
        // Di chuyển viên đạn theo hướng "phải" cục bộ
        transform.position += transform.right * speed * Time.deltaTime;
    }

    // --- HÀM MỚI: XỬ LÝ VA CHẠM ---
    // Hàm này CHỈ CHẠY khi:
    // 1. Bạn có Rigidbody2D
    // 2. Collider của bạn được check "Is Trigger"
    // 3. Vật thể khác va vào nó
    void OnTriggerEnter2D(Collider2D hitInfo)
    {

        // 1. Kiểm tra xem có va phải "Enemy" không
        // (Hãy chắc chắn Enemy của bạn có Tag là "Enemy")
        if (hitInfo.CompareTag("Enemy"))
        {
            BossHealth boss = hitInfo.GetComponent<BossHealth>();
            if (boss != null)
            {
            // Nếu trúng Boss -> Gây sát thương cho Boss
                boss.TakeDamage(damage);
            // Nổ và tự hủy
                Explode();
                return; // Dừng hàm tại đây
            }

        // 2. NẾU KHÔNG PHẢI BOSS, KIỂM TRA XEM CÓ TRÚNG ENEMY KHÔNG?
            EnemyHealth enemy = hitInfo.GetComponent<EnemyHealth>();
            if (enemy != null)
            {
            // Nếu trúng Enemy -> Gây sát thương cho Enemy
                enemy.TakeDamage(damage);
            // Nổ và tự hủy
                Explode();
                return; // Dừng hàm tại đây
            }
        }
        // (Tùy chọn) Thêm logic nếu đạn chạm đất
        else if (hitInfo.CompareTag("Ground")) // Hoặc dùng Layer: hitInfo.gameObject.layer == ...
        {
            // Nếu trúng đất -> Chỉ nổ, không gây sát thương
            Explode();
        }
    }

    // Hàm nổ (Không đổi)
    void Explode()
    {
        // Hủy việc gọi "Invoke" (để tránh nổ 2 lần)
        CancelInvoke("Explode"); 

        // Tạo hiệu ứng nổ
        if (hitEffectPrefab != null)
        {
            Instantiate(hitEffectPrefab, transform.position, Quaternion.identity);
        }
        
        // Hủy viên đạn
        Destroy(gameObject);
    }
}