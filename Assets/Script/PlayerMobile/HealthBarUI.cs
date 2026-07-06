using UnityEngine;
using UnityEngine.UI;

public class HealthBarUI : MonoBehaviour
{
    public Slider hpSlider;

    // Hàm này nhận dữ liệu máu từ bất kỳ nhân vật nào và hiển thị đúng tỉ lệ
    public void SetHealth(int currentHealth, int maxHealth)
    {
        // Bước 1: Đảm bảo Slider luôn chạy theo thang đo từ 0 đến 1
        hpSlider.minValue = 0;
        hpSlider.maxValue = 1;

        // Bước 2: Tính tỉ lệ phần trăm (Bắt buộc ép kiểu float để ra số thập phân)
        // Ví dụ: 50 / 300 = 0.1666... (khoảng 16%)
        float healthPercentage = (float)currentHealth / maxHealth;

        Debug.Log("data se set " + healthPercentage);

        // Bước 3: Gán giá trị vào thanh trượt
        hpSlider.value = healthPercentage;
    }
}