using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LoginUIManager : MonoBehaviour
{
    [Header("UI Containers")]
    public GameObject loginPanel;

    // --- CẬP NHẬT 1: TÁCH RIÊNG INPUT CHO LOGIN ---
    [Header("Login Inputs")]
    public TMP_InputField loginEmailInput;     // Đổi tên cho rõ
    public TMP_InputField loginPasswordInput;  // Đổi tên cho rõ

    // --- CẬP NHẬT 2: THÊM INPUT CHO REGISTER ---
    [Header("Register Inputs")]
    public TMP_InputField registerEmailInput;    // Kéo ô Email bên Panel Register vào đây
    public TMP_InputField registerPasswordInput; // Kéo ô Pass bên Panel Register vào đây

    [Header("Buttons")]
    public Button loginButton;
    public Button registerButton;

    [Header("Feedback UI")]
    public GameObject loadingIndicator;
    public TextMeshProUGUI errorText;

    private bool isInitialized = false;

    void Start()
    {
        InitializeUI();
    }

    void InitializeUI()
    {
        if (isInitialized) return;

        if (loginButton != null)
        {
            loginButton.onClick.RemoveAllListeners();
            loginButton.onClick.AddListener(OnLoginButtonClicked);
        }

        if (registerButton != null)
        {
            registerButton.onClick.RemoveAllListeners();
            registerButton.onClick.AddListener(OnRegisterButtonClicked);
        }

        if (loadingIndicator != null) loadingIndicator.SetActive(false);
        if (errorText != null) errorText.gameObject.SetActive(false);

        // Setup password type cho cả 2 ô
        if (loginPasswordInput != null) loginPasswordInput.contentType = TMP_InputField.ContentType.Password;
        if (registerPasswordInput != null) registerPasswordInput.contentType = TMP_InputField.ContentType.Password;

        isInitialized = true;
    }

    void Update()
    {
        // Enter để Login (Chỉ khi đang ở Login Panel)
        if (loginPanel != null && loginPanel.activeSelf)
        {
            if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
            {
                OnLoginButtonClicked();
            }
        }
    }

    // ----------------------------------------------------
    // XỬ LÝ LOGIN (Dùng Input của Login)
    // ----------------------------------------------------
    public void OnLoginButtonClicked()
    {
        // Lấy dữ liệu từ LOGIN INPUT
        string email = loginEmailInput.text.Trim();
        string password = loginPasswordInput.text;

        if (!ValidateInput(email, password)) return;

        SetLoadingState(true);

        AuthManager.Instance.Login(
            email,
            password,
            OnLoginSuccess,
            OnLoginError
        );
    }

    // ----------------------------------------------------
    // XỬ LÝ REGISTER (Dùng Input của Register)
    // ----------------------------------------------------
    public void OnRegisterButtonClicked()
    {
        // --- CẬP NHẬT 3: LẤY DỮ LIỆU TỪ REGISTER INPUT ---
        string email = registerEmailInput.text.Trim();
        string password = registerPasswordInput.text;

        Debug.Log("Register info: " + email + " - " + password);

        if (!ValidateInput(email, password)) return;

        SetLoadingState(true);

        AuthManager.Instance.Register(
            email,
            password,
            OnRegisterSuccess,
            OnRegisterError
        );
    }

    // ... (Giữ nguyên OnLoginSuccess, OnRegisterSuccess, OnError...) ...

    void OnLoginSuccess()
    {
        Debug.Log("✅ Đăng nhập thành công!");
        SetLoadingState(false);
        UnityEngine.SceneManagement.SceneManager.LoadScene("StartScene");
    }

    void OnRegisterSuccess()
    {
        Debug.Log("✅ Đăng ký thành công! Vui lòng đăng nhập.");
        SetLoadingState(false);
        AuthUISwitcher switcher = FindFirstObjectByType<AuthUISwitcher>();

        if (switcher != null) switcher.ShowLogin();
        else UnityEngine.SceneManagement.SceneManager.LoadScene("Auth");
    }

    void OnLoginError(string errorMessage)
    {
        SetLoadingState(false);
        ShowError("Đăng nhập thất bại: " + errorMessage);
    }

    void OnRegisterError(string errorMessage)
    {
        SetLoadingState(false);
        ShowError("Đăng ký thất bại: " + errorMessage);
    }

    bool ValidateInput(string email, string pass)
    {
        if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(pass))
        {
            ShowError("Vui lòng nhập đầy đủ Email và Mật khẩu.");
            return false;
        }
        return true;
    }

    private void ShowError(string message)
    {
        if (errorText != null)
        {
            errorText.text = message;
            errorText.gameObject.SetActive(true);
        }
    }

    // --- CẬP NHẬT 4: KHÓA TẤT CẢ CÁC INPUT KHI LOADING ---
    private void SetLoadingState(bool isLoading)
    {
        if (loginButton != null) loginButton.interactable = !isLoading;
        if (registerButton != null) registerButton.interactable = !isLoading;

        // Khóa input Login
        if (loginEmailInput != null) loginEmailInput.interactable = !isLoading;
        if (loginPasswordInput != null) loginPasswordInput.interactable = !isLoading;

        // Khóa input Register
        if (registerEmailInput != null) registerEmailInput.interactable = !isLoading;
        if (registerPasswordInput != null) registerPasswordInput.interactable = !isLoading;

        if (loadingIndicator != null) loadingIndicator.SetActive(isLoading);

        if (isLoading && errorText != null)
        {
            errorText.gameObject.SetActive(false);
        }
    }
}