using UnityEngine;
using UnityEngine.SceneManagement;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Cài đặt")]
    public AudioSource musicSource;

    [Header("Danh sách Nhạc")]
    public AudioClip musicMenu;
    public AudioClip musicGame;
    public AudioClip musicBoss;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            Debug.Log("Tao la instance " + Instance);
        }
        else
        {
            Destroy(gameObject);
            return; 
        }
        bool isMusicOn = PlayerPrefs.GetInt("Setting_Music", 1) == 1;
        musicSource.mute = !isMusicOn;
    }

    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        
        string sceneName = scene.name;

        if (sceneName == "Auth" || sceneName == "StartScene" || sceneName == "SceneLoading")
        {
            Debug.Log("ki vay ta");
            PlayMusic(musicMenu);
        }
        else if (sceneName == "Scene2" || sceneName == "Scene3" || sceneName == "SampleScene" )
        {
            Debug.Log("ki vay ta1");
            PlayMusic(musicGame);
        }
        else if (sceneName == "BossScene" || sceneName == "RoomBoss2")
        {
            Debug.Log("ki vay ta2");
            PlayMusic(musicBoss);
        }
    }

    public void PlayMusic(AudioClip clip)
    {
        Debug.Log("--- DEBUG PLAY MUSIC ---");

        // 1. Kiểm tra biến đầu vào
        if (clip == null)
        {
            Debug.LogError("❌ Lỗi: AudioClip bị NULL (Chưa kéo nhạc vào code)");
            return;
        }
        if (musicSource == null)
        {
            Debug.LogError("❌ Lỗi: MusicSource bị NULL (Chưa kéo Loa vào code)");
            return;
        }

        // 2. Kiểm tra trạng thái của Loa (Rất quan trọng)
        Debug.Log($"Trạng thái Loa: Enabled={musicSource.enabled}, GameObject Active={musicSource.gameObject.activeInHierarchy}");

        if (!musicSource.enabled)
        {
            Debug.LogError("❌ Lỗi: Component AudioSource đang bị TẮT (Chưa tích V)");
            // Tự động bật lên giúp bạn luôn
            musicSource.enabled = true;
            Debug.Log("✨ Đã tự động bật AudioSource lên!");
        }

        // 3. Chạy thử và bắt lỗi nếu có
        try
        {
            if (musicSource.clip == clip && musicSource.isPlaying) return;

            musicSource.clip = clip;
            musicSource.Play();
            Debug.Log("✅ THÀNH CÔNG: Đang chơi nhạc!");
        }
        catch (System.Exception e)
        {
            // Đây chính là dòng sẽ cho biết tại sao lỗi:
            Debug.LogError("☠️ TOANG RỒI! Nguyên nhân lỗi là: " + e.Message);
        }
    }

    public void MuteMusic(bool isMuted)
    {
        if (musicSource != null)
        {
            musicSource.mute = isMuted;
        }
    }
}