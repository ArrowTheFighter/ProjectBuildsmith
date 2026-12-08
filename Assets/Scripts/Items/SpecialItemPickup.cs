using System;
using System.Linq;

public class SpecialItemPickup : ItemPickup
{
    public int pickup_id;

    public void Initalize()
    {
        ScriptRefrenceSingleton.instance.saveLoadManager.OnSaveLoaded += SaveFileLoaded;
    }
    
    void SaveFileLoaded(SaveFileStruct saveFileStruct)
    {
        if(saveFileStruct.special_items_collected == null) return;
        if(saveFileStruct.special_items_collected.Contains(pickup_id))
        {
            Destroy(gameObject);
        }
    }

    public override void Pickup()
    {
        ScriptRefrenceSingleton.instance.saveLoadManager.AddSpecialItemCollected(pickup_id);
        base.Pickup();

    }
    

    
}