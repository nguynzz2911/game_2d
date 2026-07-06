using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections; // Cần dòng này cho Coroutine

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header("--- DỮ LIỆU NGƯỜI CHƠI ---")]
    public UserData currentUser; // Lưu ý: Bên PlayerCombat gọi cái này, hãy đảm bảo tên biến khớp nhau

    [Header("--- CẤU HÌNH GAME ---")]
    public GameObject[] characterPrefabs;

    [Header("--- LOGIC CHUYỂN MAP ---")]
    public string nextSpawnPointID;

    private const string LOCAL_DATA_KEY = "Local_UserData_Cache";

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);

            // Load dữ liệu cũ lên ngay khi bật game
            LoadFromPlayerPrefs();
        }
        else Destroy(gameObject);
    }

    // -------------------------------------------------------------------------
    // 1. CẬP NHẬT DỮ LIỆU TỪ GAMEPLAY (MỚI THÊM)
    // -------------------------------------------------------------------------

    // Hàm này để PlayerCombat gọi khi hồi máu hoặc mất máu
    public void UpdateHealth(int newHealth)
    {
        if (currentUser != null)
        {
            currentUser.currentHealth = newHealth;
            // Debug.Log("GameManager: Đã cập nhật máu mới: " + newHealth);

            // Tùy chọn: Nếu muốn an toàn tuyệt đối, lưu Local ngay lập tức
            SaveToPlayerPrefs();
        }
    }

    // -------------------------------------------------------------------------
    // 2. LOGIC LƯU DỮ LIỆU (SAVE & SYNC)
    // -------------------------------------------------------------------------

    // Hàm này gọi khi: Thoát game, Ẩn game, Qua màn, Hoặc dùng item xong muốn lưu ngay
    public void SaveDataAndSync()
    {
        // Bước 1: Chụp lại vị trí mới nhất (Chỉ dùng khi còn sống)
        CaptureCurrentPosition();

        // Bước 2: Lưu và Đồng bộ
        SaveToLocalAndServer();
    }

    // Hàm phụ để tránh viết lại code (Dùng cho cả lúc Chết và lúc Sống)
    private void SaveToLocalAndServer()
    {
        // 1. Lưu Local (Ưu tiên số 1 để không mất dữ liệu)
        SaveToPlayerPrefs();
        Debug.Log("💾 Đã lưu Local Cache.");

        // 2. Gửi Server (Ưu tiên số 2)
        if (APIClient.Instance != null)
        {
            StartCoroutine(APIClient.Instance.PostNoResponse<UserData>(
                "/player/save",
                currentUser,
                () => Debug.Log("☁️ Đã đồng bộ lên Server thành công!"),
                (error) => Debug.LogError("❌ Lỗi lưu Server: " + error)
            ));
        }
        else
        {
            Debug.LogWarning("⚠️ APIClient chưa sẵn sàng hoặc bị Null. Chỉ lưu ở Local.");
        }
    }

    // -------------------------------------------------------------------------
    // 3. LOGIC XỬ LÝ KHI CHẾT
    // -------------------------------------------------------------------------

    public void HandlePlayerDeath()
    {
        if (currentUser != null)
        {
            Debug.Log("💀 Player Died -> Resetting HP & Saving...");

            // A. RESET MÁU VỀ ĐẦY
            currentUser.currentHealth = currentUser.maxHealth > 0 ? currentUser.maxHealth : 100;

            // B. LƯU DỮ LIỆU (Không chụp vị trí, để player sống lại ở Save Point cũ)
            SaveToLocalAndServer();
        }

        // C. LOAD LẠI MÀN CHƠI SAU 2 GIÂY
        Invoke("ReloadScene", 2f);
    }

    void ReloadScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // -------------------------------------------------------------------------
    // 4. CÁC SỰ KIỆN HỆ THỐNG
    // -------------------------------------------------------------------------

    // Dành cho MOBILE (Khi bấm Home ẩn game)
    private void OnApplicationPause(bool pauseStatus)
    {
        if (pauseStatus)
        {
            Debug.Log("zzZ Game đang ẩn (Pause)...");
            SaveDataAndSync();
        }
    }

    // Dành cho PC (Khi bấm tắt game)
    private void OnApplicationQuit()
    {
        Debug.Log("🔌 Đang thoát game...");
        SaveDataAndSync();
    }

    // -------------------------------------------------------------------------
    // 5. CÁC HÀM HỖ TRỢ KHÁC
    // -------------------------------------------------------------------------

    public void CaptureCurrentPosition()
    {
        if (currentUser == null) return;

        GameObject player = GameObject.FindGameObjectWithTag("Player");

        if (player != null)
        {
            currentUser.posX = player.transform.position.x;
            currentUser.posY = player.transform.position.y;
            currentUser.posZ = player.transform.position.z;
            currentUser.currentSceneName = SceneManager.GetActiveScene().name;
        }
    }

    public void SetUserData(UserData newData)
    {
        currentUser = newData;
        Debug.Log($"GameManager: Load User xong: {currentUser.username}");
        SaveToPlayerPrefs();
    }

    public void SaveToPlayerPrefs()
    {
        if (currentUser == null) return;
        string json = JsonUtility.ToJson(currentUser);
        PlayerPrefs.SetString(LOCAL_DATA_KEY, json);
        PlayerPrefs.Save();
    }

    void LoadFromPlayerPrefs()
    {
        if (PlayerPrefs.HasKey(LOCAL_DATA_KEY))
        {
            string json = PlayerPrefs.GetString(LOCAL_DATA_KEY);
            currentUser = JsonUtility.FromJson<UserData>(json);
        }
    }
}