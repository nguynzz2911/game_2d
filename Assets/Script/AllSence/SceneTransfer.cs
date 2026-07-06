using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneTransfer : MonoBehaviour
{
    [Header("--- CÀI ĐẶT CHUYỂN MAP ---")]
    public string sceneToLoad;      // Tên map muốn đến (VD: Map_2)
    public string targetSpawnID;    // ID điểm xuất hiện bên map kia (VD: Cong_So_1)

    [Header("--- ĐIỀU KIỆN (ĐỂ 0 LÀ KHÔNG CẦN) ---")]
    public int minLevelRequired = 0; // Level tối thiểu
    public int goldCost = 0;         // Phí đi lại (Trừ vàng nếu đi qua)
    public bool requireBossDefeated = false; // Ví dụ: Phải diệt boss xong mới được qua

    void OnTriggerEnter2D(Collider2D other)
    {
        // Chỉ xử lý khi Player đi vào
        if (other.CompareTag("Player") && !other.isTrigger)
        {
            // BƯỚC 1: Kiểm tra điều kiện
            if (CheckConditions() == false)
            {
                // Nếu không thỏa mãn thì return luôn, không cho đi tiếp
                return;
            }

            // BƯỚC 2: Nếu có tốn phí thì trừ vàng luôn tại đây
            if (goldCost > 0)
            {
                GameManager.instance.currentUser.gold -= goldCost;
                // Nhớ cập nhật lại UI ngay (nếu muốn xịn)
                // FindFirstObjectByType<CharacterInfoUI>().UpdateUI(); 
            }

            // BƯỚC 3: Lưu địa điểm đến và Chuyển màn
            //GameManager.instance.nextSpawnPointID = targetSpawnID;
            SceneManager.LoadScene(sceneToLoad);
        }
    }

    // Hàm kiểm tra logic điều kiện
    bool CheckConditions()
    {
        var data = GameManager.instance.currentUser;

        // 1. Kiểm tra Level
        if (data.level < minLevelRequired)
        {
            Debug.Log($"<color=red>CẤM ĐI:</color> Bạn cần đạt Level {minLevelRequired} mới được qua!");
            // TODO: Bạn có thể gọi UI hiển thị thông báo lên màn hình ở đây
            return false;
        }

        // 2. Kiểm tra Vàng
        if (data.gold < goldCost)
        {
            Debug.Log($"<color=red>CẤM ĐI:</color> Bạn cần {goldCost} vàng để trả phí đi lại!");
            return false;
        }

        // 3. (Mở rộng) Kiểm tra đã diệt Boss chưa?
        // Giả sử trong UserData bạn có biến bool isBossDefeated
        /*
        if (requireBossDefeated && !data.isBossDefeated)
        {
            Debug.Log("Cửa bị khóa bởi ma thuật của Boss!");
            return false;
        }
        */

        return true; // Tất cả điều kiện đều thỏa mãn
    }
}