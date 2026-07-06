using UnityEngine;
using System;
using UnityEngine.SceneManagement;

public class AuthManager : MonoBehaviour
{
    private static AuthManager _instance;
    public static AuthManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindFirstObjectByType<AuthManager>();
                if (_instance == null)
                {
                    GameObject go = new GameObject("@AuthManager");
                    _instance = go.AddComponent<AuthManager>();
                }
            }
            return _instance;
        }
    }

    private const string ACCESS_TOKEN_KEY = "AccessToken";
    private const string REFRESH_TOKEN_KEY = "RefreshToken";

    public bool IsLoggedIn => !string.IsNullOrEmpty(GetAccessToken());

    void Awake()
    {
        if (_instance == null)
        {
            _instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else Destroy(gameObject);
    }

    void Start()
    {
        string savedToken = GetAccessToken();
        if (!string.IsNullOrEmpty(savedToken))
        {
            Debug.Log("🔍 Found saved token -> verifying...");
            if (APIClient.Instance != null)
                APIClient.Instance.SetAccessToken(savedToken);
        }
        else
        {
            Debug.Log("ℹ️ No token -> User needs to Login");
        }
    }

    public void VerifyToken(Action<bool> onResult)
    {
        if (APIClient.Instance == null)
        {
            onResult?.Invoke(false);
            return;
        }

        StartCoroutine(APIClient.Instance.GetRaw(
            "/auth/verify",
            (rawJson) =>
            {
                VerifyResponseRoot res = JsonUtility.FromJson<VerifyResponseRoot>(rawJson);

                if (res != null && res.data != null && res.data.valid)
                {
                    Debug.Log("✅ Token OK! UserID: " + res.data.userId);
                    onResult?.Invoke(true);
                }
                else
                {
                    Debug.LogWarning("⚠️ Token invalid!");
                    HandleInvalidToken();
                    onResult?.Invoke(false);
                }
            },
            (err) =>
            {
                Debug.Log("❌ Verify error: " + err);
                HandleInvalidToken();
                onResult?.Invoke(false);
            }
        ));
    }

    private void HandleInvalidToken()
    {
        ClearTokens();
        if (SceneManager.GetActiveScene().name != "Auth")
            SceneManager.LoadScene("Auth");
    }


    public void Register(string email, string password, Action onSuccess, Action<string> onError)
    {
        var req = new AuthRequest() { email = email, password = password };

        Debug.Log(email);
        if (APIClient.Instance == null) return;

        StartCoroutine(APIClient.Instance.Post<AuthRequest, AuthResponseRoot>(
            "/auth/register", req,
            (res) =>
            {
                onSuccess?.Invoke();
            },
            onError
        ));
    }

    public void Login(string email, string password, Action onSuccess, Action<string> onError)
    {
        var req = new AuthRequest() { email = email, password = password };
        if (APIClient.Instance == null) return;

        Debug.Log("eamil " + email + " " + password);

        StartCoroutine(APIClient.Instance.Post<AuthRequest, AuthResponseRoot>(
            "/auth/login", req,
            (res) =>
            {
                HandleLoginSuccess(res);
                onSuccess?.Invoke();
            },
            onError
        ));
    }

    public void Logout(Action onSuccess = null)
    {
        if (APIClient.Instance != null)
        {
            StartCoroutine(APIClient.Instance.PostNoResponse<object>(
                "/auth/logout", new { },
                () => { ClearTokens(); onSuccess?.Invoke(); },
                (e) => { ClearTokens(); onSuccess?.Invoke(); }
            ));
        }
        else
        {
            ClearTokens();
            onSuccess?.Invoke();
        }
    }

    private void HandleLoginSuccess(AuthResponseRoot res)
    {
        if (res == null || res.data == null) return;

        SaveTokens(res.data.accessToken, res.data.refreshToken);
        APIClient.Instance.SetAccessToken(res.data.accessToken);

        if (res.data.playerData != null)
        {
            Debug.Log("📥 Nhận data từ Server: " + JsonUtility.ToJson(res.data.playerData));
            string jsonFromServer = JsonUtility.ToJson(res.data.playerData);


            Debug.Log("high " + res.data.playerData.highestUnlockedLevel);
            

            UserData dataFromServer = JsonUtility.FromJson<UserData>(jsonFromServer);
            dataFromServer.currentSceneName = "Map_" + res.data.playerData.currentMapID;
            dataFromServer.characterType = res.data.playerData.characterType;
            dataFromServer.highestUnlockedLevel = res.data.playerData.highestUnlockedLevel;

            Debug.Log("from json " + dataFromServer);

            if (GameManager.instance != null)
            {
                Debug.Log($"✅ Sync thành công! User: {dataFromServer.username} - Gold: {dataFromServer.gold}");
                GameManager.instance.SetUserData(dataFromServer);
            }
        }
        else
        {
            Debug.LogWarning("⚠️ Login thành công nhưng không có playerData!");
        }
    }

    // --- STORAGE ---
    private void SaveTokens(string acc, string refT)
    {
        if (!string.IsNullOrEmpty(acc)) PlayerPrefs.SetString(ACCESS_TOKEN_KEY, acc);
        if (!string.IsNullOrEmpty(refT)) PlayerPrefs.SetString(REFRESH_TOKEN_KEY, refT);
        PlayerPrefs.Save();
    }

    private void ClearTokens()
    {
        PlayerPrefs.DeleteKey(ACCESS_TOKEN_KEY);
        PlayerPrefs.DeleteKey(REFRESH_TOKEN_KEY);
        PlayerPrefs.Save();
        APIClient.Instance?.SetAccessToken(null);
    }

    public string GetAccessToken() => PlayerPrefs.GetString(ACCESS_TOKEN_KEY, "");
}


[Serializable]
public class AuthRequest
{
    public string email;
    public string password;
}

[Serializable]
public class AuthResponseRoot
{
    public string status;
    public AuthData data; 
}

[Serializable]
public class AuthData
{
    public UserObj user;        
    public PlayerDataObj playerData; 
    public string accessToken;
    public string refreshToken;
}

[Serializable]
public class UserObj
{
    public string id;
    public string email;
    public string createdAt;
}

[Serializable]
public class PlayerDataObj
{
    public string username;
    public int level;
    public int gold;
    public int maxHealth;
    public int currentHealth;
    public int currentMapID;
    public int characterType;
    public int exp;
    public int energy;
    public int highestUnlockedLevel;
}

[Serializable]
public class VerifyResponseRoot
{
    public string status;
    public VerifyData data;
}

[Serializable]
public class VerifyData
{
    public bool valid;
    public string userId;
    public string message;
}