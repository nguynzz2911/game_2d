using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement; // Nhớ thêm dòng này để load scene

public class LevelItem : MonoBehaviour
{
    [Header("UI References")]
    public Image backgroundImage;
    public TextMeshProUGUI levelText;
    public GameObject starGroup;
    public Image[] stars;
    public Button btn;

    [Header("Assets Config")]
    public Sprite unlockedSprite;
    public Sprite lockedSprite;
    public Sprite starOn;
    public Sprite starOff;

    // Hàm Setup nhận thêm tham số string sceneName
    public void Setup(string levelIndex, string sceneName, int starCount, bool isUnlocked)
    {
        Debug.Log("setup");
        levelText.text = levelIndex.ToString();


        if (isUnlocked)
        {

            Debug.Log("1");
            backgroundImage.sprite = unlockedSprite;
            starGroup.SetActive(true);
            UpdateStars(starCount);
            btn.interactable = true;
            levelText.gameObject.SetActive(true);
        }
        else
        {

            Debug.Log("2");
            Debug.Log("Nguoc lai");
            backgroundImage.sprite = lockedSprite;
            starGroup.SetActive(false);
            btn.interactable = false;
            levelText.gameObject.SetActive(true);
        }

        // --- XỬ LÝ BẤM NÚT ---
        btn.onClick.RemoveAllListeners();
        if (isUnlocked)
        {

            Debug.Log("33");
            btn.onClick.AddListener(() =>
            {
                Debug.Log("Đang vào Level: " + levelIndex + " - Load Scene: " + sceneName);
                // Load scene theo tên được truyền vào
                SceneManager.LoadScene(sceneName);
            });
        }
        else {
            Debug.Log("canle");
        }
    }

    void UpdateStars(int count)
    {
        for (int i = 0; i < stars.Length; i++)
        {
            stars[i].sprite = (i < count) ? starOn : starOff;
        }
    }
}