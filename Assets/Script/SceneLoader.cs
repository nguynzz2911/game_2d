using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class SceneLoader : MonoBehaviour
{
    private const string TargetSceneName = "Scenes/Scene2"; // Đảm bảo tên đúng

    public void LoadGameScene()
    {
        Debug.Log("Click");
        StartCoroutine(LoadSceneAsync());
    }

    IEnumerator LoadSceneAsync()
    {
        Debug.Log("Click2");

        // 🛑 SỬA: CHỈ ĐỊNH RÕ LoadSceneMode.Single
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(TargetSceneName, LoadSceneMode.Single);

        Debug.Log("Click3");

        while (!asyncLoad.isDone)
        {
            Debug.Log("Click4");
            yield return null;
        }

        Debug.Log("Scene 2 đã tải thành công và Scene cũ đã bị UNLOAD!");
    }
}