using UnityEngine;

public class AppConfig : MonoBehaviour
{
    void Awake()
    {
        // 1. Cài đặt FPS
        QualitySettings.vSyncCount = 0; // Phải tắt VSync trước
        Application.targetFrameRate = 60;

        // 2. Cài đặt màn hình không bao giờ tắt (tốn pin hơn xíu nhưng tốt cho game)
        Screen.sleepTimeout = SleepTimeout.NeverSleep;

        // 3. Cấu hình Log (QUAN TRỌNG)
#if UNITY_EDITOR
        Debug.unityLogger.logEnabled = true;
        // Chỉ hiện log thông báo này khi ở trong Editor
        Debug.Log("✅ [AppConfig] Đã cài đặt 60 FPS - Chế độ Editor (Log ON)");
#else
        // Khi build ra máy thật -> TẮT TOÀN BỘ LOG
        Debug.unityLogger.logEnabled = false; 
#endif

        Destroy(gameObject);
    }
}