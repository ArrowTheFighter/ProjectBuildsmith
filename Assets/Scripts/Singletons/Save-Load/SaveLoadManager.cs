using UnityEngine;
using System.IO;
using System;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using System.Linq;
using System.Collections;
using Newtonsoft.Json;
using Unity.Cinemachine;
using DS.ScriptableObjects;
using EasyTextEffects.Editor.MyBoxCopy.Extensions;
using Unity.VisualScripting;

public class SaveLoadManager : MonoBehaviour
{
    private static string FilePath => Path.Combine(Application.persistentDataPath,  "saves");

    //Info to save
    [HideInInspector]
    public List<int> special_items_collected;
    [Header("Player Safe Zone")]
    public PlayerSafeZone playerSafeZone;
    [Header("Player Checkpoint Position")]
    public PlayerCheckpointPosition playerCheckpointPosition;
    [Header("Player Camera")]
    [SerializeField] public CinemachineOrbitalFollow OrbitalFollow;
    public string currentSaveFileName;
    float lastTimeSaved;
    float repeatSaveDelayAmount = 0.2f;

    //SaveObjectPosition List
    [HideInInspector]
    public List<SaveObjectPosition> saveObjectPositions = new List<SaveObjectPosition>();


    //Dialog Workers
    [HideInInspector]
    public List<DialogWorker> DialogWorkers = new List<DialogWorker>();

    //Inventory Data Savers
    public List<InventoryDataSaver> inventoryDataSavers = new List<InventoryDataSaver>();

    //Saved Cutscenes
    [HideInInspector]
    public List<NewCutsceneBuilder> savedCustsceneBuilders = new List<NewCutsceneBuilder>();

    //ISavables
    public List<ISaveable> saveables = new List<ISaveable>();

    //Repair Scripts
    public List<RepairStructure> repairScripts = new List<RepairStructure>();

    [HideInInspector]
    public List<NPCFollowTargetInput> NPCFollowTargetInputs = new List<NPCFollowTargetInput>();

    Queue<GameObject> ObjectsToDestroy = new Queue<GameObject>();
    bool isDeleting;

    SaveFileStruct saveFileStruct;

    public event Action<SaveFileStruct> OnSaveLoaded;

    [HideInInspector]
    public bool canSave = false;

    public GameSavedPopup gameSavedPopup;

    void Awake()
    {
        canSave = false;
    }

    void Start()
    {
        saveables = FindObjectsByType<MonoBehaviour>( FindObjectsInactive.Include,FindObjectsSortMode.None)
        .OfType<ISaveable>()
        .ToList();

        repairScripts = FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include,FindObjectsSortMode.None)
        .OfType<RepairStructure>().ToList();

        foreach(var reapairScript in repairScripts)
        {
            reapairScript.Initalize();
        }

        NPCFollowTargetInputs = FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include, FindObjectsSortMode.None)
        .OfType<NPCFollowTargetInput>().ToList();

        int count = saveables.OfType<LoadIfFlag>().Count();
        //Debug.Log($"LoadIfFlag saves was {count}");

        SpecialItemPickup[] specialItemPickups = FindObjectsByType<MonoBehaviour>(FindObjectsInactive.Include, FindObjectsSortMode.None)
        .OfType<SpecialItemPickup>().ToArray();

        foreach(var specialItem in specialItemPickups)
        {
            specialItem.Initalize();
        }
    }


    public void AddSpecialItemCollected(int id)
    {
        special_items_collected.Add(id);
    }

    public void AddObjectsToDestroy(GameObject _object)
    {
        ObjectsToDestroy.Enqueue(_object);
        if(!isDeleting)
        {
            StartCoroutine(DestroyObjectsLoop());
        }
    }

    IEnumerator DestroyObjectsLoop()
    {
        isDeleting = true;
        int deletionsPerFrame = 15; // you can expose this as a field if you want

        while (ObjectsToDestroy.Count > 0)
        {
            // Delete up to N items per frame
            int count = 0;
            while (ObjectsToDestroy.Count > 0 && count < deletionsPerFrame)
            {
                var obj = ObjectsToDestroy.Dequeue();
                if (obj != null)
                    Destroy(obj);
                count++;
            }

            // Wait 1 frame before continuing
            yield return null;
        }
        isDeleting = false;
        Debug.Log("Finished deleting items");
    }

    [Button]
    public void LoadTest()
    {
        LoadFile("TestFile");
    }

    public void SetCurrentSaveFileName(string name)
    {
        currentSaveFileName = name;
    }

    public void TryLoadFile(string file_name)
    {
        Debug.Log($"Trying to load save file {file_name}");
        bool fileLoaded = LoadFile(file_name);

        if(!fileLoaded)
        {
            Debug.Log($"Failed to load save file{file_name}. Starting a new game");
            SetCurrentSaveFileName(file_name);
            canSave = true;
            OnSaveLoaded?.Invoke(new SaveFileStruct());
        }
    }

    public SaveFileStruct GetSaveFileStruct(string file_name)
    {
        if(!CheckIfFileExists(file_name)) return new SaveFileStruct();
        string SaveFile = Path.Combine(FilePath, file_name + ".txt");
        string json = File.ReadAllText(SaveFile);
        SaveFileStruct saveFileStruct = JsonConvert.DeserializeObject<SaveFileStruct>(json);
        return saveFileStruct;
    }

    public bool CheckIfFileExists(string file_name)
    {
        InsureFilePathExists();
        string SaveFile = Path.Combine(FilePath, file_name + ".txt");
        if (!File.Exists(SaveFile))
        {
            return false;
        }

        try
        {
            string json = File.ReadAllText(SaveFile);
            SaveFileStruct saveFileStruct = JsonConvert.DeserializeObject<SaveFileStruct>(json);

            if (saveFileStruct == null)
            {
                Debug.LogError("Save file loaded but failed to read");
                return false;
            }

            return true;
        }
        catch(JsonException e)
        {
            Debug.Log($"JSON deserialization failed: {e.Message}");
        }
        catch (IOException e)
        {
            Debug.Log($"Could not read save file: {e.Message}");
        }
        return false;

    }

    public void TryDeleteFile(string file_name)
    {
        InsureFilePathExists();
        string SaveFile = Path.Combine(FilePath, file_name + ".txt");
        if (!File.Exists(SaveFile))
        {
            print($"no save file for file name {file_name} found.");
            return;
        }
        File.Delete(SaveFile);
        Debug.Log($"Deleted file {file_name}");
    }

    public bool LoadFile(string save_name)
    {
        
        InsureFilePathExists();
        string SaveFile = Path.Combine(FilePath, save_name + ".txt");
        if (!File.Exists(SaveFile))
        {
            print($"no save file for file name {save_name} found.");
            return false;
        }

        currentSaveFileName = save_name;
        string json = File.ReadAllText(SaveFile);
        saveFileStruct = JsonConvert.DeserializeObject<SaveFileStruct>(json);

        ScriptRefrenceSingleton.instance.timeManager.SetTime(saveFileStruct.saved_time);

        special_items_collected = saveFileStruct.special_items_collected.ToList();

        //Load Unlocked Recipes
        ScriptRefrenceSingleton.instance.gameplayUtils.inventoryManager.UnlockedRecipes = saveFileStruct.unlocked_recipes;

        //Quests
        foreach (var quest in saveFileStruct.saved_quests)
        {
            ScriptRefrenceSingleton.instance.gameplayUtils.inventoryManager.LoadSavedQuest(quest);
        }
        foreach (var quest in saveFileStruct.saved_completed_quests)
        {
            ScriptRefrenceSingleton.instance.gameplayUtils.inventoryManager.LoadSavedQuest(quest,true);
        }

        //Crafted Items
        ScriptRefrenceSingleton.instance.gameplayUtils.ItemsCrafted = saveFileStruct.crafted_items;

        //Flags
        foreach (var flag in saveFileStruct.Flags)
        {
            if (flag.Value) FlagManager.Set_Flag(flag.Key);
        }

       

        //Checkpoint Position
        playerCheckpointPosition.SetCheckpointPosition(saveFileStruct.checkpoint_position.ToVector3());

        //Player Camera
        OrbitalFollow.HorizontalAxis.Value = saveFileStruct.camera_x;
        OrbitalFollow.VerticalAxis.Value = saveFileStruct.camera_y;



        //Load Save_Object_Positions and Rotations
        foreach (var saveObject in saveObjectPositions)
        {
            if (saveObject.TryGetComponent(out NPCFollowTargetInput component))
            {
                if(!saveFileStruct.saveable_ids.Contains(component.Get_Unique_ID))
                    component.SetSkipTriggerForDuration(1);
            }
            if (saveFileStruct.SaveObjectPositions.TryGetValue(saveObject.SaveObjectID, out var pos))
                saveObject.transform.position = pos.ToVector3();
            if (saveFileStruct.SaveObjectRotations.TryGetValue(saveObject.SaveObjectID, out var rotation))
                saveObject.transform.eulerAngles = rotation.ToVector3();
        }

        //Load Dialog Workers
        foreach (var worker in DialogWorkers)
        {
            if (saveFileStruct.dialog_worker_current_dialogs.TryGetValue(worker.unique_id, out var dialog_id))
                worker.SetCurrentDialogByID(dialog_id);
            if (saveFileStruct.dialog_worker_has_marker.Contains(worker.unique_id))
            {
                worker.EnableMarker(true);
            }
            else
            {
                worker.EnableMarker(false);
            }
        }


        var orderedSaveables = saveables
            .Where(saveable => saveFileStruct.saveable_ids.Contains(saveable.Get_Unique_ID))
            .OrderBy(saveable => saveable.LoadPriority);

        foreach (var saveable in orderedSaveables)
        {
            saveable.SaveLoaded(saveFileStruct);
        }

        //Player Position
        playerSafeZone.GetComponent<Rigidbody>().MovePosition(saveFileStruct.player_position.ToVector3());
        //playerSafeZone.transform.position = saveFileStruct.player_position.ToVector3();
        playerSafeZone.transform.eulerAngles = saveFileStruct.player_rotation.ToVector3();

        //Repair Scripts
        foreach(var repair in repairScripts)
        {
            foreach(var saved_repair in saveFileStruct.repair_script_saved)
            {
                if (repair.unique_id == saved_repair.unique_id)
                {
                    repair.CInteract = saved_repair.can_interact;
                    foreach(var data in saved_repair.added_items)
                    {
                        foreach(var added_item in repair.added_items)
                        {
                            if(data.Key == added_item.item_id)
                            {
                                added_item.current_amount = data.Value;
                            }
                        }
                    }
                }
            }
            repair.SetDisplay();
        }

        //NPCFollowCheckForTriggers
        foreach(var NPCFollow in NPCFollowTargetInputs)
        {
            foreach(var savedCheckForTrigger in saveFileStruct.NPC_check_for_triggers)
            {
                if(NPCFollow.Get_Unique_ID == savedCheckForTrigger.Key)
                {
                    NPCFollow.checkingForTriggers = savedCheckForTrigger.Value;
                }
            }
        }

        OnSaveLoaded?.Invoke(saveFileStruct);
        Debug.Log("Loaded save file");
        StartCoroutine(SetCanSaveAfterDelay(1));
        ScriptRefrenceSingleton.instance.retroactiveAchievementUnlocker.TryUnlockAllAchievements();
        return true;

    }

    IEnumerator SetCanSaveAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        Debug.Log("Setting canSave to true");
        canSave = true;
    }

    [Button]
    public void SaveTest()
    {
        SaveFile("TestFile");
        
    }

    public void SaveCurrentFile(bool showPopup = true)
    {
        if(currentSaveFileName.IsNullOrEmpty()) 
            currentSaveFileName = "TestFile";
        SaveFile(currentSaveFileName,showPopup);
    }


    public bool SaveFile(string save_name, bool showPopup = true)
    {
        if(lastTimeSaved > Time.unscaledTime)
        {
            return false;
        }
        print($"canSave = {canSave}");
        if (!canSave)
        {
            if (showPopup)
            {
                gameSavedPopup.ShowCantSavePopup();
            }
            return false;
        } 
        InsureFilePathExists();
        string SaveFile = Path.Combine(FilePath, save_name + ".txt");
        SaveFileStruct saveFile = new SaveFileStruct();

        saveFile.file_name = save_name;

        saveFile.saved_time = ScriptRefrenceSingleton.instance.timeManager.GetTime();

        //Inventory saving
        saveFile.special_items_collected = special_items_collected.ToArray();

        saveFile.special_items = ScriptRefrenceSingleton.instance.gameplayUtils.inventoryManager.specialItems;
        saveFile.inventory_slots = new List<SaveableInventroySlot>();
        foreach (InventorySlot slot in ScriptRefrenceSingleton.instance.gameplayUtils.inventoryManager.inventorySlots)
        {
            saveFile.inventory_slots.Add(new SaveableInventroySlot(slot.isEmpty, slot.slot_id, slot.inventoryItemStack));
        }

        //Unlocked Recipes
        saveFile.unlocked_recipes = ScriptRefrenceSingleton.instance.gameplayUtils.inventoryManager.UnlockedRecipes;

        //Crafted Items
        saveFile.crafted_items = ScriptRefrenceSingleton.instance.gameplayUtils.ItemsCrafted;

        //Quests
        foreach (var quest in ScriptRefrenceSingleton.instance.gameplayUtils.inventoryManager.activeQuests)
        {

            bool quest_is_pinned = ScriptRefrenceSingleton.instance.gameplayUtils.inventoryManager.activedPinnedQuests
                .Any(item => item.storedQuestData.ID == quest.QuestData.ID);

            SaveableQuestInfo saveableQuestInfo = new SaveableQuestInfo(quest, quest_is_pinned);

            foreach (QuestObjective questObjective in quest.QuestData.questObjectives)
            {
                saveableQuestInfo.completed_objectives.Add(questObjective.isComplete);
            }

            saveFile.saved_quests.Add(saveableQuestInfo);

        }

        foreach (var quest in ScriptRefrenceSingleton.instance.gameplayUtils.inventoryManager.CompletedQuests)
        {

            bool quest_is_complete = false;

            SaveableQuestInfo saveableQuestInfo = new SaveableQuestInfo(quest, quest_is_complete);

            saveableQuestInfo.is_complete = true;
            saveFile.saved_completed_quests.Add(saveableQuestInfo);

        }

        //Player position
        saveFile.player_position = new SerializableVector3(playerSafeZone.safePos);
        saveFile.player_rotation = new SerializableVector3(playerSafeZone.transform.eulerAngles);

        //Checkpoint position
        saveFile.checkpoint_position = new SerializableVector3(playerCheckpointPosition.pos);

        //Player camera
        saveFile.camera_x = OrbitalFollow.HorizontalAxis.Value;
        saveFile.camera_y = OrbitalFollow.VerticalAxis.Value;

        //Save Object Positions
        foreach (SaveObjectPosition saveObjectPosition in saveObjectPositions)
        {
            if(saveObjectPosition.TryGetComponent(out NPCFollowTargetInput component) && component.isMoving)
            {
                if(component.LastMoveObjectTrigger != null && component.LastMoveObjectTrigger.SavePos != null)
                {
                    saveFile.SaveObjectPositions.Add(saveObjectPosition.SaveObjectID, new SerializableVector3(component.LastMoveObjectTrigger.SavePos.position));
                    saveFile.SaveObjectRotations.Add(saveObjectPosition.SaveObjectID, new SerializableVector3(component.LastMoveObjectTrigger.SavePos.eulerAngles));
                }
                else
                {
                    saveFile.SaveObjectPositions.Add(saveObjectPosition.SaveObjectID, new SerializableVector3(component.target.position));
                    saveFile.SaveObjectRotations.Add(saveObjectPosition.SaveObjectID, new SerializableVector3(component.target.eulerAngles));
                }
                    
            }
            else
            {
                saveFile.SaveObjectPositions.Add(saveObjectPosition.SaveObjectID, new SerializableVector3(saveObjectPosition.transform.position));
                saveFile.SaveObjectRotations.Add(saveObjectPosition.SaveObjectID, new SerializableVector3(saveObjectPosition.transform.eulerAngles));
            }
            
        }

        //Flags
        saveFile.Flags = FlagManager.Get_Flag_Dictionary();

        //Dialog Workers
        saveFile = SaveDialogIDs(saveFile);

        //ISaveables
        foreach (var saveable in saveables)
        {
            if(((Component)saveable) == null) continue;
            if (saveable.Get_Should_Save)
            {
                saveFile.saveable_ids.Add(saveable.Get_Unique_ID);
            }
        }

        //Inventory Data Savers
        foreach(var inventory in inventoryDataSavers)
        {
            saveFile.saved_inventory_savers.Add(new SerializableInventory(inventory.unique_id, inventory.savedSlots));
        }

        //Repair Scripts
        foreach(var repair in repairScripts)
        {
            Dictionary<string,int> added_items = new Dictionary<string, int>();
            foreach(var data in repair.added_items)
            {
                added_items.Add(data.item_id,data.current_amount);
            }
            saveFile.repair_script_saved.Add(new SaveableRepairInfo(repair.unique_id,repair.CInteract,added_items));
        }

        //NPCFollowTargetCheckForTriggers
        foreach(var NPCFollow in NPCFollowTargetInputs)
        {
            saveFile.NPC_check_for_triggers.Add(NPCFollow.Get_Unique_ID, NPCFollow.checkingForTriggers);
        }

        string json = JsonConvert.SerializeObject(saveFile, Formatting.Indented); // true = pretty print
        File.WriteAllText(SaveFile, json);
        Debug.Log("Saved settings to " + SaveFile);

        if(showPopup)
        {
            gameSavedPopup.ShowPopup();
        }

        lastTimeSaved = Time.unscaledTime + repeatSaveDelayAmount;

        return true;
    }
    
    SaveFileStruct SaveDialogIDs(SaveFileStruct saveFileStruct)
    {
        foreach (var worker in DialogWorkers)
        {
            if (worker.hasMarker) saveFileStruct.dialog_worker_has_marker.Add(worker.unique_id);
            int dialog_id = -1;
            switch (worker.currentDialogSO)
            {
                case DSDialogueSO dSDialogueSO:
                    dialog_id = dSDialogueSO.unique_id;
                    break;
                case DSCloseDialogSO dSCloseDialogSO:
                    dialog_id = dSCloseDialogSO.unique_id;
                    break;
            }
            if (dialog_id != -1)
            {
                saveFileStruct.dialog_worker_current_dialogs.Add(worker.unique_id, dialog_id);
            }
        }
        return saveFileStruct;
    }

    void InsureFilePathExists()
    {
        if (!Directory.Exists(FilePath))
        {
            Directory.CreateDirectory(FilePath);
        }
    }
}

[Serializable]
public class SaveFileStruct
{

    public SaveFileStruct()
    {
        SaveObjectPositions = new Dictionary<int, SerializableVector3>();
        SaveObjectRotations = new Dictionary<int, SerializableVector3>();
        Flags = new Dictionary<string, bool>();
        dialog_worker_current_dialogs = new Dictionary<int, int>();
        dialog_worker_has_marker = new List<int>();
        saveable_ids = new List<int>();
        saved_quests = new List<SaveableQuestInfo>();
        saved_completed_quests = new List<SaveableQuestInfo>();
        saved_inventory_savers = new List<SerializableInventory>();
        unlocked_recipes = new List<string>();
        crafted_items = new Dictionary<string, int>();
        repair_script_saved = new List<SaveableRepairInfo>();
        NPC_check_for_triggers = new Dictionary<int, bool>();
    }

    public string file_name;
    public int[] special_items_collected;

    public float saved_time;

    //Inventory
    public Dictionary<string, int> special_items;
    public List<SaveableInventroySlot> inventory_slots;
    public List<string> unlocked_recipes;

    //Quests
    public List<SaveableQuestInfo> saved_quests;
    public List<SaveableQuestInfo> saved_completed_quests;

    //Crafted Items
    public Dictionary<string, int> crafted_items;

    //Player position
    public SerializableVector3 player_position;
    public SerializableVector3 player_rotation;
    
    //Player checkpoint position
    public SerializableVector3 checkpoint_position;

    //Player Camera
    public float camera_x;
    public float camera_y;

    //SaveObjectPositions
    public Dictionary<int, SerializableVector3> SaveObjectPositions;
    public Dictionary<int, SerializableVector3> SaveObjectRotations;

    //Flags
    public Dictionary<string, bool> Flags;

    //Dialog Workers
    public Dictionary<int, int> dialog_worker_current_dialogs;
    public List<int> dialog_worker_has_marker;


    //SavableIDS
    public List<int> saveable_ids;

    //Inventory Data Savers
    public List<SerializableInventory> saved_inventory_savers;

    //Repair Scripts
    public List<SaveableRepairInfo> repair_script_saved;

    //NPCFollowTargetInputCheckingForTriggers
    public Dictionary<int,bool> NPC_check_for_triggers;


}

[Serializable]
public struct SerializableVector3
{
    public float x, y, z;

    public SerializableVector3(Vector3 v3)
    {
        x = v3.x;
        y = v3.y;
        z = v3.z;
    }

    public Vector3 ToVector3() => new Vector3(x, y, z);
}

[Serializable]
public struct SaveableQuestInfo
{
    public string quest_id;
    public bool is_pinned;
    public bool is_complete;
    public List<bool> completed_objectives;

    public SaveableQuestInfo(QuestInfo questInfo, bool isComplete = false)
    {
        quest_id = questInfo.QuestData.ID;
        is_complete = questInfo.IsComplete;
        is_pinned = isComplete;
        completed_objectives = new List<bool>();
    }
}

[Serializable]
public class SerializableInventory
{
    public int inventory_id;
    public List<SaveableInventroySlot> saved_inventory_slots;

    public SerializableInventory() {}

    public SerializableInventory(int id, List<InventorySlot> slots)
    {
        inventory_id = id;
        saved_inventory_slots = new List<SaveableInventroySlot>();
        foreach (var slot in slots)
        {
            saved_inventory_slots.Add(new SaveableInventroySlot(slot));
        }
    }

}

[Serializable]
public struct SaveableRepairInfo
{
    public SaveableRepairInfo(int _id, bool _can_interact, Dictionary<string,int> _added_items)
    {
        unique_id = _id;
        can_interact = _can_interact;
        added_items = _added_items;
    }

    public int unique_id;
    public bool can_interact;
    public Dictionary<string,int> added_items;

}