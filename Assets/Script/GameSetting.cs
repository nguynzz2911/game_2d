using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameSetting : MonoBehaviour
{
    [Header("--- CÀI ĐẶT ÂM THANH (SOUND) ---")]
    public Button btnSound;
    public Sprite iconSoundOn;
    public Sprite iconSoundOff;

    [Header("--- CÀI ĐẶT NHẠC NỀN (MUSIC) ---")]
    public Button btnMusic;
    public Sprite iconMusicOn;
    public Sprite iconMusicOff;

    private bool isSoundOn = true;
    private bool isMusicOn = true;

    [SerializeField] private string ratingUrl = "https://play.google.com/store/apps";

    void Start()
    {
        isSoundOn = PlayerPrefs.GetInt("Setting_Sound", 1) == 1;
        isMusicOn = PlayerPrefs.GetInt("Setting_Music", 1) == 1;
        UpdateSoundUI();
        UpdateMusicUI();
    }

    public void ToggleSound()
    {
        isSoundOn = !isSoundOn;

        PlayerPrefs.SetInt("Setting_Sound", isSoundOn ? 1 : 0);
        PlayerPrefs.Save();

        UpdateSoundUI();
    }

    public void ToggleMusic()
    {
        isMusicOn = !isMusicOn;

        PlayerPrefs.SetInt("Setting_Music", isMusicOn ? 1 : 0);
        PlayerPrefs.Save();

        UpdateMusicUI();
    }


    void UpdateSoundUI()
    {
        AudioListener.volume = isSoundOn ? 1f : 0f;

        if (btnSound != null)
        {
            btnSound.image.sprite = isSoundOn ? iconSoundOn : iconSoundOff;
        }

        Debug.Log("🔊 Sound: " + (isSoundOn ? "Bật" : "Tắt"));
    }

    void UpdateMusicUI()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.MuteMusic(!isMusicOn);
        }
        if (btnMusic != null)
        {
            btnMusic.image.sprite = isMusicOn ? iconMusicOn : iconMusicOff;
        }

        Debug.Log("🎶 Music: " + (isMusicOn ? "Bật" : "Tắt"));
    }

    public void OpenInformationModal()
    {

        Debug.Log("⭐ [RATING] Đang mở đường dẫn đánh giá...");
        Application.OpenURL(ratingUrl);
    }

    public void GoToMainMenu()
    {
        Debug.Log("🏠 [HOME] Đang về màn hình chính...");
        Time.timeScale = 1f;
        SceneManager.LoadScene("StartScene");
    }

    public void OnLogoutClicked()
    {
        Debug.Log("🚪 [SETTING] Người dùng bấm nút Đăng xuất từ cài đặt.");

        if (AuthManager.Instance != null)
        {
            AuthManager.Instance.Logout(() =>
            {
                Debug.Log("✅ Đăng xuất thành công -> Chuyển Scene");
                SceneManager.LoadScene("Auth");
            });
        }
        else
        {
            Debug.LogError("❌ Lỗi: Không tìm thấy AuthManager trong Scene này!");
        }

    }
}