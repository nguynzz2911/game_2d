using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LoadingController : MonoBehaviour
{
    public Slider loadingSlider;
    public string lobbySceneName = "StartScene"; // Tên màn hình game chính
    public string authSceneName = "Auth";   // Tên màn hình đăng nhập

    void Start()
    {
        StartCoroutine(LoadGameSequence());
    }

    IEnumerator LoadGameSequence()
    {
        // 1. Reset thanh loading về 0
        loadingSlider.value = 0;

        // --- GIAI ĐOẠN 1: VERIFY TOKEN ---
        Debug.Log("⏳ Bắt đầu kiểm tra token...");

        // Chạy thanh load ảo đến 20% trong lúc chờ
        float fakeLoad = 0;
        while (fakeLoad < 0.2f)
        {
            fakeLoad += Time.deltaTime;
            loadingSlider.value = fakeLoad;
            yield return null;
        }

        bool isCheckDone = false;
        bool isSuccess = false;

        // Gọi hàm Verify bên AuthManager
        AuthManager.Instance.VerifyToken((result) =>
        {
            isSuccess = result;
            isCheckDone = true;
        });

        // Đợi kết quả từ server (quan trọng)
        while (!isCheckDone)
        {
            yield return null;
        }

        if (isSuccess)
        {
            // --- GIAI ĐOẠN 2: LOAD SCENE NGẦM (ASYNC) ---
            Debug.Log("✅ Token ngon -> Đang tải tài nguyên game...");

            AsyncOperation operation = SceneManager.LoadSceneAsync(lobbySceneName);
            operation.allowSceneActivation = false; // KHOAN! Đừng chuyển cảnh vội

            // Trong lúc Unity đang load ngầm, ta update thanh slider
            while (!operation.isDone)
            {
                // operation.progress chỉ chạy từ 0 -> 0.9
                float progress = Mathf.Clamp01(operation.progress / 0.9f);

                // Map progress vào đoạn từ 20% -> 90% của slider
                // Công thức: start + (percent * (end - start))
                float targetValue = 0.2f + (progress * 0.7f);

                // Dùng Lerp để thanh chạy mượt mà, không bị giật cục
                loadingSlider.value = Mathf.Lerp(loadingSlider.value, targetValue, Time.deltaTime * 5);

                // Khi Unity báo đã load xong (progress >= 0.9)
                if (operation.progress >= 0.9f)
                {
                    // --- GIAI ĐOẠN 3: "KÉO CỐ" LÊN 100% CHO ĐẸP ---
                    // Lúc này data đã xong, nhưng slider có thể mới ở 80-90%.
                    // Ta cho vòng lặp chạy nốt để fill đầy thanh.

                    loadingSlider.value = 1f; // Gán cứng luôn hoặc Lerp nhanh

                    Debug.Log("✨ Load xong 100% -> Chờ 0.5s rồi vào game");
                    yield return new WaitForSeconds(0.5f); // Dừng lại 1 chút cho user nhìn thấy 100%

                    // BÙM! Cho phép vào game
                    operation.allowSceneActivation = true;
                }
                yield return null;
            }
        }
        else
        {
            // Token lỗi -> Về Auth
            Debug.Log("⚠️ Token lỗi -> Về màn đăng nhập");
            loadingSlider.value = 1f; // Load nhanh lên 100% rồi đổi
            yield return new WaitForSeconds(0.5f);
            SceneManager.LoadScene(authSceneName);
        }
    }
}