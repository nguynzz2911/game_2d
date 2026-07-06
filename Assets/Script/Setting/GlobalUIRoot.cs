using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class GlobalUIRoot : MonoBehaviour
{
    public static GlobalUIRoot Instance;

    [Header("Cấu hình UI")]
    public GameObject settingsButton;
    public List<string> allowedScenes;

    void Awake()
    {
        Debug.Log($"[GlobalUI] 1. Awake đang chạy trên object: {gameObject.name}");

        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            Debug.Log("[GlobalUI] -> Đã khởi tạo Singleton và đánh dấu DontDestroyOnLoad.");
        }
        else
        {
            Debug.Log("[GlobalUI] -> Phát hiện bản sao, đang tự hủy.");
            Destroy(gameObject);
        }
    }

    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
        Debug.Log("[GlobalUI] 2. Đã đăng ký lắng nghe sự kiện chuyển Scene.");
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    // Hàm này chạy mỗi khi có Scene mới tải xong
    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        string sceneMoiTai = scene.name;
        Debug.Log($"[GlobalUI] 3. SỰ KIỆN: Vừa tải xong Scene tên là: '{sceneMoiTai}'");

        // Kiểm tra xem nút có bị NULL không (do chưa kéo thả)
        if (settingsButton == null)
        {
            Debug.LogError("[GlobalUI] ❌ LỖI NGHIÊM TRỌNG: Bạn chưa kéo Nút Bánh Răng vào ô Settings Button trong Inspector!");
            return;
        }

        // In ra danh sách các scene cho phép để so sánh
        Debug.Log($"[GlobalUI] -> Danh sách cho phép hiện nút: {string.Join(", ", allowedScenes)}");

        // Kiểm tra logic
        if (allowedScenes.Contains(sceneMoiTai))
        {
            Debug.Log($"[GlobalUI] ✅ TÌM THẤY '{sceneMoiTai}' trong danh sách -> Lệnh: HIỆN NÚT.");
            settingsButton.SetActive(true);
        }
        else
        {
            Debug.Log($"[GlobalUI] ⛔ '{sceneMoiTai}' không có trong danh sách -> Lệnh: ẨN NÚT.");
            settingsButton.SetActive(false);
        }

        // Kiểm tra thực tế xem nút đã bật chưa
        Debug.Log($"[GlobalUI] -> Trạng thái thực tế của nút (ActiveSelf) hiện tại là: {settingsButton.activeSelf}");

        // Kiểm tra xem cha của nút (Canvas) có đang bị tắt không?
        if (!settingsButton.activeInHierarchy && settingsButton.activeSelf)
        {
            Debug.LogWarning("[GlobalUI] ⚠️ CẢNH BÁO: Nút đã bật (ActiveSelf=true) nhưng vẫn không hiện! Có thể do CANVAS cha đang bị tắt.");
        }
    }
}