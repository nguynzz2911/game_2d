using System;
using System.Collections;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

public class APIClient : MonoBehaviour
{
    public static APIClient Instance { get; private set; }

    [Header("API Configuration")]
    [SerializeField] private string baseURL = "http://192.168.0.6:5000/api"; 

    private string accessToken;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void SetAccessToken(string token)
    {
        accessToken = token;
    }

    // --- 1. GET RAW (Lấy chuỗi JSON gốc, không ép kiểu) ---
    public IEnumerator GetRaw(string endpoint, Action<string> onSuccess, Action<string> onError)
    {
        string url = baseURL + endpoint;

        using (UnityWebRequest request = UnityWebRequest.Get(url))
        {
            SetHeaders(request);

            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.Success)
            {
                onSuccess?.Invoke(request.downloadHandler.text);
            }
            else
            {
                onError?.Invoke(request.error);
            }
        }
    }

    // --- 2. GET (Tự động ép kiểu sang T) ---
    public IEnumerator Get<T>(string endpoint, Action<T> onSuccess, Action<string> onError)
    {
        string url = baseURL + endpoint;

        using (UnityWebRequest request = UnityWebRequest.Get(url))
        {
            SetHeaders(request);

            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.Success)
            {
                try
                {
                    string jsonResponse = request.downloadHandler.text;
                    // THAY ĐỔI: Parse trực tiếp vào T, không qua wrapper trung gian
                    T response = JsonUtility.FromJson<T>(jsonResponse);
                    onSuccess?.Invoke(response);
                }
                catch (Exception e)
                {
                    Debug.LogError("JSON Parse Error: " + e.Message);
                    onError?.Invoke("Parse error");
                }
            }
            else
            {
                onError?.Invoke(request.error);
            }
        }
    }

    // --- 3. POST CÓ TRẢ VỀ DỮ LIỆU (Login, Register...) ---
    public IEnumerator Post<TRequest, TResponse>(string endpoint, TRequest data, Action<TResponse> onSuccess, Action<string> onError)
    {
        string url = baseURL + endpoint;
        string jsonData = JsonUtility.ToJson(data);

        Debug.Log("base url " + baseURL);

        using (UnityWebRequest request = new UnityWebRequest(url, "POST"))
        {
            byte[] bodyRaw = Encoding.UTF8.GetBytes(jsonData);
            request.uploadHandler = new UploadHandlerRaw(bodyRaw);
            request.downloadHandler = new DownloadHandlerBuffer();

            SetHeaders(request);

            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.Success)
            {
                try
                {
                    string jsonResponse = request.downloadHandler.text;
                    // Debug.Log($"Response form {endpoint}: {jsonResponse}");

                    // THAY ĐỔI: Parse trực tiếp vào TResponse
                    // Điều này khớp với AuthResponseRoot bên AuthManager
                    TResponse response = JsonUtility.FromJson<TResponse>(jsonResponse);

                    Debug.Log("réponse " + response);
                    onSuccess?.Invoke(response);
                }
                catch (Exception e)
                {
                    Debug.LogError($"JSON Parse Error ({endpoint}): {e.Message}");
                    onError?.Invoke("Parse error");
                }
            }
            else
            {
                // In ra lỗi chi tiết từ server (ví dụ: "Email đã tồn tại")
                string errorMsg = request.downloadHandler.text;
                Debug.LogError($"API Error ({endpoint}): {errorMsg}");
                onError?.Invoke(request.error + ": " + errorMsg);
            }
        }
    }

    // --- 4. POST KHÔNG CẦN TRẢ VỀ (Logout, SaveGame...) ---
    public IEnumerator PostNoResponse<TRequest>(string endpoint, TRequest data, Action onSuccess, Action<string> onError)
    {
        string url = baseURL + endpoint;
        string jsonData = JsonUtility.ToJson(data);

        using (UnityWebRequest request = new UnityWebRequest(url, "POST"))
        {
            byte[] bodyRaw = Encoding.UTF8.GetBytes(jsonData);
            request.uploadHandler = new UploadHandlerRaw(bodyRaw);
            request.downloadHandler = new DownloadHandlerBuffer();

            SetHeaders(request);

            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.Success)
            {
                onSuccess?.Invoke();
            }
            else
            {
                onError?.Invoke(request.error + ": " + request.downloadHandler.text);
            }
        }
    }





    // --- HÀM PHỤ SET HEADER (Cho gọn code) ---
    private void SetHeaders(UnityWebRequest request)
    {
        request.SetRequestHeader("Content-Type", "application/json");
        if (!string.IsNullOrEmpty(accessToken))
        {
            request.SetRequestHeader("Authorization", "Bearer " + accessToken);
        }
    }
}