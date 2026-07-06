using UnityEngine;

// Script này phải được gắn vào GameObject Cửa/Cổng (có Collider 2D và Is Trigger BẬT)
public class Teleporter : MonoBehaviour
{
    [Header("Vị trí Đích")]
    [Tooltip("Vị trí mà nhân vật sẽ được dịch chuyển đến.")]
    public Transform destinationPoint;

    [Header("Cài đặt")]
    [Tooltip("Tag của đối tượng có thể dịch chuyển (thường là Player).")]
    public string targetTag = "Player";

    // Hàm này được gọi khi một Collider khác chạm vào Trigger Collider của Cửa
    private void OnTriggerEnter2D(Collider2D other)
    {
        // 1. Kiểm tra xem đối tượng chạm vào có phải là Player không
        if (other.CompareTag(targetTag))
        {
            // Kiểm tra xem đã gán vị trí đích chưa
            if (destinationPoint != null)
            {
                // Lấy component Rigidbody2D của nhân vật (nếu có)
                Rigidbody2D rb = other.GetComponent<Rigidbody2D>();

                // Nếu có Rigidbody, dừng vận tốc trước khi dịch chuyển để tránh lỗi vật lý
                if (rb != null)
                {
                    rb.linearVelocity = Vector2.zero;
                }

                // 2. Dịch chuyển (Teleport) nhân vật đến vị trí đích
                other.transform.position = destinationPoint.position;

                Debug.Log($"{other.name} đã được dịch chuyển đến {destinationPoint.name}");
            }
            else
            {
                Debug.LogError($"Lỗi: Cửa {gameObject.name} chưa gán vị trí đích (Destination Point)!");
            }
        }
    }
}