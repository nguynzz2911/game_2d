# Unity C# Scripts - Usage Guide

## 📁 File Scripts

Bạn có 4 scripts chính trong folder `Unity/`:

1. **APIClient.cs** - HTTP client để giao tiếp với server
2. **AuthManager.cs** - Quản lý đăng ký, đăng nhập, JWT tokens
3. **PlayerDataManager.cs** - Quản lý dữ liệu người chơi
4. **RewardManager.cs** - Quản lý daily rewards

## 🎯 Cài đặt trong Unity

### Bước 1: Setup GameObject

1. Tạo Empty GameObject tên "**GameManagers**"
2. Attach tất cả 4 scripts vào GameObject này
3. Cấu hình `baseURL` trong **APIClient**:
   - Development: `http://localhost:5000/api`
   - Production: `https://your-app.onrender.com/api`

### Bước 2: Chạy khi game start

```csharp
// GameInitializer.cs
using UnityEngine;

public class GameInitializer : MonoBehaviour
{
    void Start()
    {
        // Kiểm tra đã đăng nhập chưa
        if (AuthManager.Instance.IsLoggedIn)
        {
            // Auto-load player data
            PlayerDataManager.Instance.LoadPlayerData(
                onSuccess: () => {
                    Debug.Log("Player data loaded!");
                    CheckDailyReward();
                }
            );
        }
        else
        {
            // Hiện màn hình login
            ShowLoginScreen();
        }
    }

    void CheckDailyReward()
    {
        RewardManager.Instance.GetDailyRewardStatus(
            onSuccess: () => {
                if (RewardManager.Instance.CanClaimToday())
                {
                    // Hiện popup daily reward
                    ShowDailyRewardPopup();
                }
            }
        );
    }
}
```

## 🔐 Authentication Examples

### Đăng ký tài khoản mới

```csharp
public class RegisterUI : MonoBehaviour
{
    public InputField emailInput;
    public InputField passwordInput;
    public Button registerButton;

    void Start()
    {
        registerButton.onClick.AddListener(OnRegisterClicked);
    }

    void OnRegisterClicked()
    {
        string email = emailInput.text;
        string password = passwordInput.text;

        AuthManager.Instance.Register(email, password,
            onSuccess: () => {
                Debug.Log("Registration successful!");
                // Tự động load data sau khi đăng ký
                PlayerDataManager.Instance.LoadPlayerData(
                    onSuccess: () => {
                        SceneManager.LoadScene("GameScene");
                    }
                );
            },
            onError: (error) => {
                Debug.LogError("Registration failed: " + error);
                ShowErrorMessage(error);
            }
        );
    }
}
```

### Đăng nhập

```csharp
public class LoginUI : MonoBehaviour
{
    public InputField emailInput;
    public InputField passwordInput;
    public Button loginButton;

    void Start()
    {
        loginButton.onClick.AddListener(OnLoginClicked);
    }

    void OnLoginClicked()
    {
        string email = emailInput.text;
        string password = passwordInput.text;

        AuthManager.Instance.Login(email, password,
            onSuccess: () => {
                Debug.Log("Login successful!");
                // Load player data
                PlayerDataManager.Instance.LoadPlayerData(
                    onSuccess: () => {
                        SceneManager.LoadScene("GameScene");
                    }
                );
            },
            onError: (error) => {
                Debug.LogError("Login failed: " + error);
                ShowErrorMessage("Sai email hoặc mật khẩu!");
            }
        );
    }
}
```

### Đăng xuất

```csharp
public void OnLogoutClicked()
{
    AuthManager.Instance.Logout(
        onSuccess: () => {
            Debug.Log("Logged out!");
            SceneManager.LoadScene("LoginScene");
        }
    );
}
```

## 💾 Player Data Examples

### Hiển thị thông tin người chơi

```csharp
public class PlayerUI : MonoBehaviour
{
    public Text levelText;
    public Text goldText;
    public Text expText;
    public Slider expSlider;

    void Start()
    {
        // Subscribe to data loaded event
        PlayerDataManager.Instance.OnDataLoaded += UpdateUI;
        
        // Load data
        PlayerDataManager.Instance.LoadPlayerData();
    }

    void UpdateUI(PlayerData data)
    {
        levelText.text = "Level: " + data.level;
        goldText.text = "Gold: " + data.gold;
        expText.text = "EXP: " + data.exp;
        
        // Update EXP slider (assume 100 EXP per level)
        expSlider.value = data.exp / 100f;
    }

    void OnDestroy()
    {
        PlayerDataManager.Instance.OnDataLoaded -= UpdateUI;
    }
}
```

### Cập nhật và lưu dữ liệu

```csharp
public class GameController : MonoBehaviour
{
    // Khi người chơi nhặt vàng
    public void OnGoldCollected(int amount)
    {
        PlayerDataManager.Instance.AddGold(amount);
        
        // Auto-save sau khi thay đổi
        PlayerDataManager.Instance.SavePlayerData(
            onSuccess: () => Debug.Log("Gold saved!")
        );
    }

    // Khi người chơi tăng level
    public void OnLevelUp(int newLevel)
    {
        PlayerDataManager.Instance.UpdateLevel(newLevel);
        PlayerDataManager.Instance.UpdateExp(0); // Reset EXP
        
        PlayerDataManager.Instance.SavePlayerData();
    }

    // Khi người chơi nhặt item
    public void OnItemCollected(string itemId)
    {
        PlayerDataManager.Instance.AddInventoryItem(itemId, 1);
        PlayerDataManager.Instance.SavePlayerData();
    }

    // Khi dùng item
    public void OnItemUsed(string itemId)
    {
        PlayerDataManager.Instance.RemoveInventoryItem(itemId, 1);
        
        // Apply item effect (implement your logic here)
        ApplyItemEffect(itemId);
        
        PlayerDataManager.Instance.SavePlayerData();
    }
}
```

### Auto-save

```csharp
// Auto-save đã được tích hợp sẵn trong PlayerDataManager
// Mặc định: lưu tự động mỗi 60 giây

// Disable auto-save nếu muốn:
// - Bỏ check "Auto Save" trong Inspector
// - Hoặc code:
void Start()
{
    // Tắt auto-save, chỉ save thủ công
    PlayerDataManager.Instance.autoSave = false;
}
```

## 🎁 Daily Reward Examples

### Hiển thị Daily Reward UI

```csharp
public class DailyRewardUI : MonoBehaviour
{
    public GameObject rewardPanel;
    public Text streakText;
    public Text rewardText;
    public Button claimButton;

    void Start()
    {
        claimButton.onClick.AddListener(OnClaimClicked);
        
        // Get status
        RewardManager.Instance.GetDailyRewardStatus(
            onSuccess: () => {
                UpdateUI();
            }
        );
    }

    void UpdateUI()
    {
        DailyRewardStatus status = RewardManager.Instance.CurrentStatus;

        if (status.canClaim)
        {
            // Có thể nhận reward
            rewardPanel.SetActive(true);
            streakText.text = $"Day {status.dayStreak + 1}";
            rewardText.text = $"+{status.nextReward.gold} Gold\n+{status.nextReward.exp} EXP";
            claimButton.interactable = true;
        }
        else
        {
            // Đã nhận rồi
            claimButton.interactable = false;
            streakText.text = $"Current Streak: {status.dayStreak} days";
            rewardText.text = "Come back tomorrow!";
        }
    }

    void OnClaimClicked()
    {
        RewardManager.Instance.ClaimDailyReward(
            onSuccess: (claimed) => {
                Debug.Log($"Claimed! +{claimed.reward.gold} gold");
                
                // Show animation/popup
                ShowRewardAnimation(claimed.reward);
                
                // Update UI
                UpdateUI();
                
                // Save player data (reward đã tự động add vào PlayerData)
                PlayerDataManager.Instance.SavePlayerData();
            },
            onError: (error) => {
                Debug.LogError("Claim failed: " + error);
                ShowErrorMessage("Bạn đã nhận thưởng hôm nay rồi!");
            }
        );
    }

    void ShowRewardAnimation(DailyReward reward)
    {
        // Implement your animation here
        Debug.Log($"🎁 Daily Reward! +{reward.gold} Gold, +{reward.exp} EXP");
    }
}
```

### Check streak khi vào game

```csharp
public class MainMenuController : MonoBehaviour
{
    public GameObject dailyRewardNotification;

    void Start()
    {
        // Kiểm tra có thể claim không
        RewardManager.Instance.GetDailyRewardStatus(
            onSuccess: () => {
                if (RewardManager.Instance.CanClaimToday())
                {
                    // Hiện dấu chấm đỏ notification
                    dailyRewardNotification.SetActive(true);
                }
            }
        );
    }

    public void OnDailyRewardButtonClicked()
    {
        // Mở popup daily reward
        OpenDailyRewardPopup();
    }
}
```

## 🎒 Inventory Examples

### Hiển thị inventory

```csharp
public class InventoryUI : MonoBehaviour
{
    public Transform inventoryGrid;
    public GameObject itemSlotPrefab;

    void Start()
    {
        LoadInventory();
    }

    void LoadInventory()
    {
        PlayerData data = PlayerDataManager.Instance.CurrentData;
        
        if (data == null || data.inventory == null)
            return;

        // Clear grid
        foreach (Transform child in inventoryGrid)
            Destroy(child.gameObject);

        // Spawn item slots
        foreach (InventoryItem item in data.inventory)
        {
            GameObject slot = Instantiate(itemSlotPrefab, inventoryGrid);
            ItemSlot slotScript = slot.GetComponent<ItemSlot>();
            slotScript.Setup(item.itemId, item.count);
        }
    }
}
```

### Sử dụng item qua API

```csharp
public class ItemSlot : MonoBehaviour
{
    private string itemId;
    public Text countText;

    public void Setup(string id, int count)
    {
        itemId = id;
        countText.text = count.ToString();
    }

    public void OnUseButtonClicked()
    {
        // Call API to use item
        StartCoroutine(APIClient.Instance.Post<UseItemRequest, List<InventoryItem>>(
            "/inventory/use",
            new UseItemRequest { itemId = itemId },
            (inventory) => {
                Debug.Log("Item used!");
                // Update local data
                PlayerDataManager.Instance.CurrentData.inventory = inventory;
                // Refresh UI
                FindObjectOfType<InventoryUI>().LoadInventory();
            },
            (error) => {
                Debug.LogError("Failed to use item: " + error);
            }
        ));
    }
}

[Serializable]
public class UseItemRequest
{
    public string itemId;
}
```

## ⚙️ Settings Example

```csharp
public class SettingsUI : MonoBehaviour
{
    public Slider volumeSlider;
    public Dropdown languageDropdown;

    void Start()
    {
        // Load current settings
        PlayerData data = PlayerDataManager.Instance.CurrentData;
        if (data != null && data.settings != null)
        {
            volumeSlider.value = data.settings.volume;
            // Set language dropdown...
        }

        volumeSlider.onValueChanged.AddListener(OnVolumeChanged);
    }

    void OnVolumeChanged(float value)
    {
        // Update local data
        PlayerDataManager.Instance.UpdateSettings(value, "en");
        
        // Apply volume
        AudioListener.volume = value;
        
        // Save to server
        PlayerDataManager.Instance.SavePlayerData();
    }
}
```

## 🔄 Refresh Token Example

```csharp
// Auto refresh khi access token hết hạn
public class APIErrorHandler : MonoBehaviour
{
    void Start()
    {
        // Subscribe to API errors
        // Implement logic để handle lỗi 401 Unauthorized
    }

    public void OnAPIError(string error)
    {
        if (error.Contains("401") || error.Contains("expired"))
        {
            // Token expired, refresh it
            AuthManager.Instance.RefreshAccessToken(
                onSuccess: () => {
                    Debug.Log("Token refreshed, retry request");
                    // Retry failed request
                },
                onError: (refreshError) => {
                    Debug.LogError("Refresh failed, logout");
                    // Force logout
                    AuthManager.Instance.Logout(() => {
                        SceneManager.LoadScene("LoginScene");
                    });
                }
            );
        }
    }
}
```

## 💡 Best Practices

1. **Luôn kiểm tra IsLoggedIn trước khi gọi API**
```csharp
if (!AuthManager.Instance.IsLoggedIn)
{
    ShowLoginScreen();
    return;
}
```

2. **Subscribe events để update UI realtime**
```csharp
void OnEnable()
{
    PlayerDataManager.Instance.OnDataLoaded += UpdateUI;
    RewardManager.Instance.OnRewardClaimed += ShowRewardAnimation;
}

void OnDisable()
{
    PlayerDataManager.Instance.OnDataLoaded -= UpdateUI;
    RewardManager.Instance.OnRewardClaimed -= ShowRewardAnimation;
}
```

3. **Handle errors gracefully**
```csharp
onError: (error) => {
    Debug.LogError(error);
    ShowUserFriendlyMessage("Không thể kết nối server. Vui lòng thử lại!");
}
```

4. **Save data trước khi quit game**
```csharp
void OnApplicationQuit()
{
    if (AuthManager.Instance.IsLoggedIn)
    {
        PlayerDataManager.Instance.SavePlayerData();
    }
}
```

---

**Chúc bạn code game thành công! 🎮**
