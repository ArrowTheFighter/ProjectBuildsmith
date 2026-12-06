using System;
using UnityEngine;

public class CollectEnoughItemsAchievement : MonoBehaviour
{

    [SerializeField] string achievementID;
    [SerializeField] ItemInfo[] requirements;
    bool unlocked;

    void Awake()
    {
        ScriptRefrenceSingleton.OnScriptLoaded += SubscribeToInventory;
    }

    void SubscribeToInventory()
    {
        ScriptRefrenceSingleton.instance.gameplayUtils.inventoryManager.OnInventoryUpdated += TryUnlockAchievement;
    }

    void TryUnlockAchievement()
    {
        if(unlocked) return;
        foreach(var itemInfo in requirements)
        {
            if (ScriptRefrenceSingleton.instance.gameplayUtils.get_item_holding_amount(itemInfo.item_id) < itemInfo.item_amount)
            {
                return;
            }
        }
        ScriptRefrenceSingleton.instance.steamAchievementManager.UnlockAchievement(achievementID);
        unlocked = true;
    }

    
}

[Serializable]
struct ItemInfo
{
    public string item_id;
    public int item_amount;
}
