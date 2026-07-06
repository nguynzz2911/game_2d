using UnityEngine;

public class ShockwaveProjectile : MonoBehaviour
{
    [Header("Cấu hình Sóng xung kích")]
    // Tốc độ ban đầu (có thể tùy chỉnh trong Inspector)
    public float initialSpeed = 5f; 
    public float acceleration = 10f; 
    public float maxLifeTime = 5f; 
    
    [Header("Sát thương (Được ghi đè bởi Boss)")]
    [HideInInspector] public int damage; // BIẾN NÀY ĐƯỢC BOSS GHI ĐÈ

    private float currentSpeed;
    private int direction; // -1 cho trái, 1 cho phải
    
    // Gán Rigidbody để tránh lỗi nếu bạn có ý định dùng Collider2D
    private Rigidbody2D rb; 

    void Start()
    {
        // Khởi tạo tốc độ và vật lý
        currentSpeed = initialSpeed;
        rb = GetComponent<Rigidbody2D>();

        // Tự hủy sau một khoảng thời gian
        Destroy(gameObject, maxLifeTime);
    }

    /// <summary>
    /// Khởi tạo hướng di chuyển và sát thương (được gọi từ BossAIs2.cs)
    /// </summary>
    /// <param name="facingDirection">1 (phải) hoặc -1 (trái)</param>
    /// <param name="projectileDamage">Giá trị sát thương được truyền từ Boss</param>
    public void Initialize(int facingDirection, int projectileDamage) // <--- THÊM THAM SỐ SÁT THƯƠNG
    {
        direction = facingDirection;
        damage = projectileDamage; // Ghi đè sát thương mặc định bằng sát thương của Boss

        // Lật hình ảnh (nếu cần)
        if (direction < 0)
        {
            Vector3 scale = transform.localScale;
            scale.x *= -1;
            transform.localScale = scale;
        }
    }

    void Update()
    {
        // Tăng tốc và Di chuyển
        currentSpeed += acceleration * Time.deltaTime;
        
        // Sử dụng Transform.Translate cho di chuyển không liên quan đến vật lý
        transform.Translate(Vector2.right * direction * currentSpeed * Time.deltaTime);
    }
    
    void OnTriggerEnter2D(Collider2D other)
    {
        // Gây sát thương khi chạm Player
        PlayerCombat playerHealth = other.GetComponent<PlayerCombat>();
        if (playerHealth != null)
        {
            playerHealth.TakeDamage(damage);
            Destroy(gameObject); // Hủy sóng xung kích sau khi đánh trúng
            return; // Đã tìm thấy Player, không kiểm tra tiếp
        }
        
        // Nếu chạm đất hoặc tường, hủy shockwave
        if (other.CompareTag("Ground") || other.CompareTag("Wall")) 
        {
            Destroy(gameObject);
        }
    }
}