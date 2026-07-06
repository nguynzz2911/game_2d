using UnityEngine;

public class ClickTester : MonoBehaviour
{
    // Hàm này sẽ được gọi mỗi khi nút bấm được nhấn.
    // Lưu ý: Phải là public và không có tham số để gắn vào sự kiện On Click() trong Inspector.
    public void TestClick()
    {
        // In ra thông báo trong cửa sổ Console của Unity.
        Debug.Log("🎉 Nút ĐÃ được nhấn! Sự kiện click hoạt động.");
    }
}