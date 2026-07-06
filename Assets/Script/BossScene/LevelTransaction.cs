using UnityEngine;
using UnityEngine.SceneManagement; // [QUAN TRỌNG] Phải có thư viện này mới chuyển cảnh được

public class LevelTransaction : MonoBehaviour
{
    [Header("Settings")]
    // Tên màn chơi muốn chuyển tới. Bạn có thể gõ "BossScene" trực tiếp ở đây hoặc sửa trong Inspector
    public string sceneToLoad = "BossScene";

    // Hàm này tự động chạy khi có vật thể bay vào vùng Trigger
    private void OnTriggerEnter2D(Collider2D other)
    {
        // 1. Kiểm tra xem cái bay vào có phải là Player không?
        // (Tránh việc quái vật hay viên đạn bay vào cũng làm chuyển cảnh)
        if (other.CompareTag("Player"))
        {
            Debug.Log("Player đã chạm cổng! Đang chuyển sang: " + sceneToLoad);
            
            // 2. Thực hiện chuyển cảnh
            SceneManager.LoadScene(sceneToLoad);
        }
    }
}