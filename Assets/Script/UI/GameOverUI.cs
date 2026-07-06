using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverUI : MonoBehaviour
{
    [Header("UI Root")]
    public GameObject gameOverCanvas;

    [Header("Timing")]
    public float showDelay = 2f;

    private bool isShown;

    void Awake()
    {
        if (gameOverCanvas == null) gameOverCanvas = gameObject;
    }

    public void ShowGameOver()
    {
        gameObject.SetActive(true);
        if (isShown) return;
        isShown = true;
        StartCoroutine(ShowRoutine());
    }

    private IEnumerator ShowRoutine()
    {
        // Chờ một chút animation (nếu cần)
        yield return new WaitForSecondsRealtime(showDelay);

        // Đảm bảo Canvas hiện lên (nếu biến gameOverCanvas khác gameObject)
        if (gameOverCanvas != null) gameOverCanvas.SetActive(true);
        
        // Dừng game
        Time.timeScale = 0f;
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;
        Scene current = SceneManager.GetActiveScene();
        SceneManager.LoadScene(current.buildIndex);
    }

    public void QuitToScene(string sceneName)
    {
        Time.timeScale = 1f;
        if (!string.IsNullOrEmpty(sceneName))
        {
            SceneManager.LoadScene(sceneName);
        }
    }
}
