using UnityEngine;
using UnityEngine.SceneManagement; // Bắt buộc để chuyển cảnh

public class SceneController : MonoBehaviour
{
    // Hàm này cho phép bạn gõ tên Scene trực tiếp trong Inspector
    public void ChangeScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }
}