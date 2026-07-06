using UnityEngine;
using Unity.Cinemachine; // Hoặc dùng "using Cinemachine;" tùy phiên bản bạn cài
using UnityEngine.UI;

public class LevelSpawner : MonoBehaviour
{
    [Header("Điểm xuất hiện mặc định")]
    public Transform defaultSpawnPoint;

    void Start()
    {
        SpawnPlayer();
    }

    void SpawnPlayer()
    {
        // --- BƯỚC 1: KIỂM TRA DỮ LIỆU ---
        if (GameManager.instance == null || GameManager.instance.currentUser == null)
        {
            Debug.LogError("Lỗi: Không tìm thấy GameManager hoặc UserData!");
            return;
        }

        // Lấy ID nhân vật từ dữ liệu người dùng
        int charID = GameManager.instance.currentUser.characterType;

        // Kiểm tra Prefab
        if (GameManager.instance.characterPrefabs == null || charID >= GameManager.instance.characterPrefabs.Length)
        {
            Debug.LogError("Lỗi: Chưa gắn Prefab vào GameManager hoặc ID nhân vật sai!");
            return;
        }

        // --- BƯỚC 2: XÁC ĐỊNH VỊ TRÍ (LOGIC THÔNG MINH) ---
        Vector3 spawnPos = defaultSpawnPoint != null ? defaultSpawnPoint.position : Vector3.zero;
        bool positionFound = false;

        // Ưu tiên 1: Tìm cổng dịch chuyển (Nếu có ID cổng)
        string targetID = GameManager.instance.nextSpawnPointID;
        //if (!string.IsNullOrEmpty(targetID))
        //{
        //    SpawnPoint singleSpawn = FindFirstObjectByType<SpawnPoint>(); // Tìm spawn point trong map
        //    // Lưu ý: Nếu map có nhiều cổng, bạn cần dùng FindObjectsOfType và vòng lặp như bài trước
        //    // Ở đây tôi giả định logic tìm 1 cái khớp ID
        //    if (singleSpawn != null && singleSpawn.spawnID == targetID)
        //    {
        //        spawnPos = singleSpawn.transform.position;
        //        GameManager.instance.nextSpawnPointID = ""; // Reset ID
        //        positionFound = true;
        //    }
        //}

        // Ưu tiên 2: Load từ Save (Nếu không đi qua cổng và đúng Map)
        if (!positionFound && GameManager.instance.currentUser.currentSceneName == UnityEngine.SceneManagement.SceneManager.GetActiveScene().name)
        {
            //Debug.Log("check luu map");
            //UserData data = GameManager.instance.currentUser;
            //if (data.posX != 0 || data.posY != 0)
            //{
            //    spawnPos = new Vector3(data.posX, data.posY, data.posZ);
            //    positionFound = true;
            //}

            //else
            //{

            //}
        }
        Debug.Log("check luu map");

        // --- BƯỚC 3: SINH NHÂN VẬT ---
        GameObject prefabToSpawn = GameManager.instance.characterPrefabs[charID];
        GameObject playerObj = Instantiate(prefabToSpawn, spawnPos, Quaternion.identity);


        // --- BƯỚC 4: KẾT NỐI JOYSTICK ---
        VirtualJoystick joystickUI = FindFirstObjectByType<VirtualJoystick>();
        if (joystickUI != null)
        {
            var moveScript = playerObj.GetComponent<PlayerMovementMobile>();
            if (moveScript != null)
            {
                moveScript.joystick = joystickUI;
            }
        }



        // --- BƯỚC 6: KẾT NỐI CÁC NÚT SKILL ---
        PlayerCombatMobile combatScript = playerObj.GetComponent<PlayerCombatMobile>();
        PlayerMovementMobile jumpScript = playerObj.GetComponent<PlayerMovementMobile>();

        if (combatScript != null)
        {
            // 1. Nút Đánh thường
            ConnectButton("Btn_Attack", combatScript.OnButtonSkill1);

            // 2. Nút Skill 1 (Gán vào hàm Skill 2 của code cũ)
            ConnectButton("Skill_1", combatScript.OnButtonSkill2);

            // 3. Nút Chiêu cuối (Gán vào hàm Skill 3 của code cũ)
            ConnectButton("Skill_2", combatScript.OnButtonSkill3);

            Debug.Log("✅ Đã kết nối hệ thống chiến đấu!");
        }

        if (jumpScript != null)
        {
            // Kết nối nút Nhảy
            ConnectButton("Btn_Jump", jumpScript.OnJumpButton);
        }

        // Cập nhật UI Máu (nếu có)
        CharacterInfoUI infoUI = FindFirstObjectByType<CharacterInfoUI>();
        if (infoUI != null) infoUI.UpdateUI();
    }

    // --- HÀM PHỤ TRỢ ---
    void ConnectButton(string buttonName, UnityEngine.Events.UnityAction action)
    {
        GameObject btnObj = GameObject.Find(buttonName);
        if (btnObj != null)
        {
            Button btn = btnObj.GetComponent<Button>();
            if (btn != null)
            {
                btn.onClick.RemoveAllListeners(); // Xóa sự kiện cũ
                btn.onClick.AddListener(action);  // Thêm sự kiện mới
            }
        }
        else
        {
            Debug.LogWarning($"⚠️ Không tìm thấy nút: '{buttonName}'. Kiểm tra lại tên trong Hierarchy!");
        }
    }
}