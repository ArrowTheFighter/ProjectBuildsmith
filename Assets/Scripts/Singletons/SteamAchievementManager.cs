using UnityEngine;
using Steamworks;

public class SteamAchievementManager : MonoBehaviour
{
    public void UnlockAchievement(string achievement_id)
    {
        if (!SteamManager.Initialized)
        {
            Debug.Log("SteamManger was not Initialized");
            return;
        }

        bool success = SteamUserStats.SetAchievement(achievement_id);

        if (success)
        {
            SteamUserStats.StoreStats();
            Debug.Log($"Achievement unlocked: {achievement_id}");
        }
        else
        {
            Debug.Log($"Achievement unlock failed for achievement: {achievement_id}");
        }
    }

    public void ResetAchievement(string achievement_id)
    {
        if (!SteamManager.Initialized)
        {
            return;
        }

        bool success = SteamUserStats.ClearAchievement(achievement_id);

        if (success)
        {
            SteamUserStats.StoreStats();
            Debug.Log($"Achievement reset: {achievement_id}");
        }
        else
        {
            Debug.LogError($"Failed to reset achievement: {achievement_id}");
        }
    }

    [ContextMenu("Reset All Achievements")]
    public void ResetAllAchievements()
    {
        if (!SteamManager.Initialized)
            return;

        SteamUserStats.ResetAllStats(true);
        SteamUserStats.StoreStats();

        Debug.Log("All Steam achievements reset!");
    }

}