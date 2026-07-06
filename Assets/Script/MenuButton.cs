using UnityEngine;

public class MenuButton : MonoBehaviour
{
    // Cần đảm bảo modalContainer được kéo thả vào Inspector
    public GameObject modalContainer;

    // Nếu bạn có ModalBackground, bạn cần khai báo nó ở đây
    // public GameObject modalBackground; 

    void Awake()
    {
        // Khởi tạo trạng thái ẩn mặc định.
        if (modalContainer != null)
        {
            modalContainer.SetActive(false);
            // Nếu bạn có modalBackground, hãy đảm bảo nó cũng ẩn ở đây.
        }
    }

    // Hàm chuyển đổi trạng thái, được gắn vào sự kiện On Click() của nút
    public void ToggleModal()
    {
        if (modalContainer == null)
        {
            Debug.LogError("Lỗi: Modal Container chưa được gán trong Inspector.");
            return;
        }

        // 1. Kiểm tra trạng thái hiện tại
        bool isModalCurrentlyActive = modalContainer.activeSelf;

        // 2. Chuyển đổi trạng thái
        if (isModalCurrentlyActive)
        {
            // Nếu đang hiển thị (true), thì ẩn đi (false)
            modalContainer.SetActive(false);
            Debug.Log("Đóng Modal.");

            // Bạn cũng nên ẩn ModalBackground ở đây nếu có
            // if (modalBackground != null) modalBackground.SetActive(false);
        }
        else
        {
            // Nếu đang ẩn (false), thì hiển thị (true)
            modalContainer.SetActive(true);
            Debug.Log("Mở Modal.");

            // Bạn cũng nên hiển thị ModalBackground ở đây nếu có
            // if (modalBackground != null) modalBackground.SetActive(true);
        }
    }

    // Xóa hàm OpenModal và CloseModal cũ
    // Bạn cần sửa lại sự kiện On Click() trong Inspector để gọi hàm ToggleModal() mới.
}