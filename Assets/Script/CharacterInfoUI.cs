using UnityEngine;
using UnityEngine.UI;
using TMPro; // Thư viện cho TextMeshPro

public class CharacterInfoUI : MonoBehaviour
{
    [Header("--- TEXT INFO (Kéo các UI vào đây) ---")]
    public TextMeshProUGUI txtName;
    public TextMeshProUGUI txtLevel;
    public TextMeshProUGUI txtGold;

    [Header("--- AVATAR ---")]
    public Image imgAvatar;
    public Sprite defaultAvatar;

    [Header("--- HEALTH SYSTEM ---")]
    // Cách 1: Dùng script riêng (như code cũ của bạn)
    public HealthBarUI healthBarUI;

    // Cách 2: Dùng trực tiếp Image Fill (Nhanh gọn, khuyên dùng nếu chưa viết script HealthBarUI)
    public Image hpFillImage;

    // --- SỬA ĐỔI QUAN TRỌNG: Dùng Update thay vì Start ---
    void Update()
    {
        // Gọi hàm cập nhật liên tục mỗi khung hình
        UpdateUI();
    }

    public void UpdateUI()
    {
        // 1. Kiểm tra an toàn (Tránh lỗi đỏ console)
        if (GameManager.instance == null || GameManager.instance.currentUser == null) return;

        // 2. Lấy dữ liệu nhanh
        var data = GameManager.instance.currentUser;

        // 3. CẬP NHẬT TEXT
        if (txtName != null) txtName.text = data.username;
        if (txtLevel != null) txtLevel.text = "Lv. " + data.level;
        if (txtGold != null) txtGold.text = FormatNumber(data.gold);

        // 4. CẬP NHẬT THANH MÁU
        // Ưu tiên dùng script HealthBarUI nếu bạn đã gán
        if (healthBarUI != null)
        {
            healthBarUI.SetHealth(data.currentHealth, data.maxHealth);
        }
        // Nếu không, dùng cách trực tiếp Image Fill (như trong hình bạn gửi trước đó)
        else if (hpFillImage != null)
        {
            // Tính toán tỷ lệ (Ép kiểu float để ra số thập phân)
            float ratio = (float)data.currentHealth / data.maxHealth;
            hpFillImage.fillAmount = ratio; // Image phải để Type là Filled
        }

        // 5. CẬP NHẬT AVATAR (Logic ví dụ)
        /*
        if (imgAvatar != null)
        {
             // Ví dụ: Load avatar theo CharacterType hoặc ID
             // imgAvatar.sprite = ...
        }
        */
    }

    // Hàm làm đẹp số (Ví dụ: 1000 thành 1,000)
    string FormatNumber(int num)
    {
        return num.ToString("N0");
    }
}