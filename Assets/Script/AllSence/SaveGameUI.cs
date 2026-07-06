using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;

public class SaveGameUI : MonoBehaviour
{
    [Header("--- KÉO UI VÀO ĐÂY ---")]
    public Button saveButton;       // Nút Save
    public TextMeshProUGUI statusText;         // Dòng chữ báo trạng thái (VD: Đang lưu...)

    void Start()
    {
        // Gắn sự kiện bấm nút bằng code (hoặc bạn kéo thả ở Inspector cũng được)
        if (saveButton != null)
        {
            Debug.Log("da tao ");
            saveButton.onClick.AddListener(OnSaveClicked);
        }

        // Ẩn dòng chữ trạng thái đi lúc đầu
        if (statusText != null) statusText.text = "";
    }

    void OnSaveClicked()
    {

        Debug.Log("hello");
        // 1. Khóa nút lại để tránh user bấm liên tục (Spam)
        if (saveButton != null) saveButton.interactable = false;

        // 2. Hiện thông báo "Đang lưu..."
        if (statusText != null)
        {
            statusText.text = "Đang lưu dữ liệu...";
            statusText.color = Color.yellow; // Màu vàng cảnh báo
        }

        // 3. GỌI HÀM LƯU BÊN GAMEMANAGER
        if (GameManager.instance != null)
        {
            GameManager.instance.SaveDataAndSync();
        }

        // 4. Tạo hiệu ứng chờ (Giả lập delay để người chơi kịp đọc chữ)
        StartCoroutine(ResetButtonRoutine());
    }

    IEnumerator ResetButtonRoutine()
    {
        // Chờ 1.5 giây (Giả vờ như đang gửi mạng, hoặc chờ mạng thật)
        yield return new WaitForSeconds(1.5f);

        // Báo thành công
        if (statusText != null)
        {
            statusText.text = "✅ Đã lưu thành công!";
            statusText.color = Color.green; // Màu xanh xác nhận
        }

        // Chờ thêm 1 giây nữa cho người chơi sướng
        yield return new WaitForSeconds(1f);

        // Reset lại như cũ
        if (statusText != null) statusText.text = "";
        if (saveButton != null) saveButton.interactable = true; // Mở khóa nút
    }
}