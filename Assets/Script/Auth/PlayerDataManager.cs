using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Manages player data synchronization with server
/// Auto-saves when data changes
/// </summary>
public class PlayerDataManager : MonoBehaviour
{
    public static PlayerDataManager Instance { get; private set; }

    [Header("Settings")]
    [SerializeField] private bool autoSave = true;
    [SerializeField] private float autoSaveInterval = 60f; // seconds

    // Current player data
    public PlayerData CurrentData { get; private set; }

    // Events
    public event Action<PlayerData> OnDataLoaded;
    public event Action<PlayerData> OnDataSaved;
    public event Action OnDataReset;

    private float autoSaveTimer = 0f;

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

    private void Update()
    {
        if (autoSave && AuthManager.Instance.IsLoggedIn)
        {
            autoSaveTimer += Time.deltaTime;
            if (autoSaveTimer >= autoSaveInterval)
            {
                autoSaveTimer = 0f;
                SavePlayerData();
            }
        }
    }

    /// <summary>
    /// Load player data from server
    /// </summary>
    public void LoadPlayerData(Action onSuccess = null, Action<string> onError = null)
    {
        StartCoroutine(APIClient.Instance.Get<PlayerData>(
            "/player/data",
            (data) =>
            {
                CurrentData = data;
                OnDataLoaded?.Invoke(data);
                onSuccess?.Invoke();
                Debug.Log("Player data loaded successfully");
            },
            (error) =>
            {
                onError?.Invoke(error);
                Debug.LogError("Failed to load player data: " + error);
            }
        ));
    }

    /// <summary>
    /// Save player data to server
    /// </summary>
    public void SavePlayerData(Action onSuccess = null, Action<string> onError = null)
    {
        if (CurrentData == null)
        {
            Debug.LogWarning("No player data to save");
            return;
        }

        StartCoroutine(APIClient.Instance.Post<PlayerData, PlayerData>(
            "/player/save",
            CurrentData,
            (data) =>
            {
                CurrentData = data;
                OnDataSaved?.Invoke(data);
                onSuccess?.Invoke();
                Debug.Log("Player data saved successfully");
            },
            (error) =>
            {
                onError?.Invoke(error);
                Debug.LogError("Failed to save player data: " + error);
            }
        ));
    }

    /// <summary>
    /// Reset player progress
    /// </summary>
    public void ResetPlayerData(Action onSuccess = null, Action<string> onError = null)
    {
        StartCoroutine(APIClient.Instance.PostNoResponse<object>(
            "/player/reset",
            new { },
            () =>
            {
                LoadPlayerData(() =>
                {
                    OnDataReset?.Invoke();
                    onSuccess?.Invoke();
                    Debug.Log("Player data reset successfully");
                });
            },
            onError
        ));
    }

    // Helper methods to update player data locally
    public void UpdateLevel(int level)
    {
        if (CurrentData != null)
        {
            CurrentData.level = level;
        }
    }

    public void UpdateExp(int exp)
    {
        if (CurrentData != null)
        {
            CurrentData.exp = exp;
        }
    }

    public void AddGold(int amount)
    {
        if (CurrentData != null)
        {
            CurrentData.gold += amount;
        }
    }

    public void SpendGold(int amount)
    {
        if (CurrentData != null)
        {
            CurrentData.gold -= amount;
        }
    }

    public void UpdateEnergy(int energy)
    {
        if (CurrentData != null)
        {
            CurrentData.energy = energy;
        }
    }

    public void UpdateSettings(float volume, string language)
    {
        if (CurrentData != null && CurrentData.settings != null)
        {
            CurrentData.settings.volume = volume;
            CurrentData.settings.language = language;
        }
    }

    public void AddInventoryItem(string itemId, int count)
    {
        if (CurrentData != null && CurrentData.inventory != null)
        {
            InventoryItem existingItem = CurrentData.inventory.Find(item => item.itemId == itemId);
            if (existingItem != null)
            {
                existingItem.count += count;
            }
            else
            {
                CurrentData.inventory.Add(new InventoryItem { itemId = itemId, count = count });
            }
        }
    }

    public void RemoveInventoryItem(string itemId, int count)
    {
        if (CurrentData != null && CurrentData.inventory != null)
        {
            InventoryItem existingItem = CurrentData.inventory.Find(item => item.itemId == itemId);
            if (existingItem != null)
            {
                existingItem.count -= count;
                if (existingItem.count <= 0)
                {
                    CurrentData.inventory.Remove(existingItem);
                }
            }
        }
    }
}

// Player data models
[Serializable]
public class PlayerData
{
    public int level;
    public int exp;
    public int gold;
    public int energy;
    public PlayerSettings settings;
    public List<InventoryItem> inventory;
    public string lastLogin;
}

[Serializable]
public class PlayerSettings
{
    public float volume;
    public string language;
}

[Serializable]
public class InventoryItem
{
    public string itemId;
    public int count;
}
