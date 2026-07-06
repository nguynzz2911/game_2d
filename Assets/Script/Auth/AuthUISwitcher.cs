using UnityEngine;

public class AuthUISwitcher : MonoBehaviour
{
    [Header("Kéo 2 cái Panel vào đây")]
    public GameObject loginPanel;
    public GameObject registerPanel;

    // Hàm gọi khi bấm nút "Đăng Ký ngay" ở màn hình Login
    public void ShowRegister()
    {
        loginPanel.SetActive(false);   // Tắt Login
        registerPanel.SetActive(true); // Bật Register
    }

    // Hàm gọi khi bấm nút "Quay lại đăng nhập" ở màn hình Register
    public void ShowLogin()
    {
        loginPanel.SetActive(true);    // Bật Login
        registerPanel.SetActive(false); // Tắt Register
    }
}