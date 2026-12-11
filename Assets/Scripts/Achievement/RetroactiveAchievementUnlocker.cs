using System;
using UnityEngine;

public class RetroactiveAchievementUnlocker : MonoBehaviour
{
    [SerializeField] UnlockGroup[] unlockGroups;
    
    public void TryUnlockAllAchievements()
    {
        foreach(var group in unlockGroups)
        {
            if(FlagManager.Get_Flag_Value(group.FlagRequirement))
            {
                ScriptRefrenceSingleton.instance.steamAchievementManager.UnlockAchievement(group.AchievementID);
            }
        }
    }
}

[Serializable]
class UnlockGroup
{
    public string FlagRequirement;
    public string AchievementID;
}
