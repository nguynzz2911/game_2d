using System;
using UnityEngine;

/// <summary>
/// Manages daily reward system
/// Check status and claim rewards
/// </summary>
public class RewardManager : MonoBehaviour
{
    public static RewardManager Instance { get; private set; }

    // Current reward status
    public DailyRewardStatus CurrentStatus { get; private set; }

    // Events
    public event Action<DailyRewardStatus> OnStatusUpdated;
    public event Action<DailyRewardClaimed> OnRewardClaimed;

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

    /// <summary>
    /// Get daily reward status
    /// </summary>
    public void GetDailyRewardStatus(Action onSuccess = null, Action<string> onError = null)
    {
        StartCoroutine(APIClient.Instance.Get<DailyRewardStatus>(
            "/reward/daily/status",
            (status) =>
            {
                CurrentStatus = status;
                OnStatusUpdated?.Invoke(status);
                onSuccess?.Invoke();
                Debug.Log($"Daily Reward Status - Can Claim: {status.canClaim}, Streak: {status.dayStreak}");
            },
            (error) =>
            {
                onError?.Invoke(error);
                Debug.LogError("Failed to get daily reward status: " + error);
            }
        ));
    }

    /// <summary>
    /// Claim daily reward
    /// </summary>
    public void ClaimDailyReward(Action<DailyRewardClaimed> onSuccess = null, Action<string> onError = null)
    {
        StartCoroutine(APIClient.Instance.Post<object, DailyRewardClaimed>(
            "/reward/daily/claim",
            new { },
            (claimed) =>
            {
                OnRewardClaimed?.Invoke(claimed);
                
                // Apply rewards to player data
                if (claimed.reward != null)
                {
                    PlayerDataManager.Instance.AddGold(claimed.reward.gold);
                    PlayerDataManager.Instance.UpdateExp(
                        PlayerDataManager.Instance.CurrentData.exp + claimed.reward.exp
                    );
                }

                // Refresh status
                GetDailyRewardStatus();

                onSuccess?.Invoke(claimed);
                Debug.Log($"Daily Reward Claimed! Day {claimed.dayStreak} - Gold: {claimed.reward.gold}, Exp: {claimed.reward.exp}");
            },
            (error) =>
            {
                onError?.Invoke(error);
                Debug.LogError("Failed to claim daily reward: " + error);
            }
        ));
    }

    /// <summary>
    /// Check if player can claim today
    /// </summary>
    public bool CanClaimToday()
    {
        return CurrentStatus != null && CurrentStatus.canClaim;
    }

    /// <summary>
    /// Get current day streak
    /// </summary>
    public int GetCurrentStreak()
    {
        return CurrentStatus != null ? CurrentStatus.dayStreak : 0;
    }

    /// <summary>
    /// Get next reward preview
    /// </summary>
    public DailyReward GetNextReward()
    {
        return CurrentStatus?.nextReward;
    }
}

// Reward models
[Serializable]
public class DailyRewardStatus
{
    public bool canClaim;
    public int dayStreak;
    public string lastClaimDate;
    public DailyReward nextReward;
}

[Serializable]
public class DailyRewardClaimed
{
    public bool success;
    public int dayStreak;
    public DailyReward reward;
    public string lastClaimDate;
}

[Serializable]
public class DailyReward
{
    public int gold;
    public int exp;
}
