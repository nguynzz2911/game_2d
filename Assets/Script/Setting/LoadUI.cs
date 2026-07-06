using UnityEngine;
using UnityEngine.SceneManagement; // Bắt buộc để quản lý Scene

public class LoadUI : MonoBehaviour
{
    [Header("Cấu hình")]
    public string uiSceneName = "GlobalUI";

    void Start()
    {

        Debug.Log("Log ui ");
        LoadGlobalUI();
    }

    void LoadGlobalUI()
    {   
        for (int i = 0; i < SceneManager.sceneCount; i++)
        {

            Debug.Log("Log ui 3");
            Scene scene = SceneManager.GetSceneAt(i);

            Debug.Log("titi " + scene.name);
            if (scene.name == uiSceneName)
            {

                Debug.Log("Log ui  3");
                Debug.Log($"[SystemLoader] Scene '{uiSceneName}' đã tồn tại. Không tải lại.");
                return;
            }
        }
        SceneManager.LoadSceneAsync(uiSceneName, LoadSceneMode.Additive);
    }
}