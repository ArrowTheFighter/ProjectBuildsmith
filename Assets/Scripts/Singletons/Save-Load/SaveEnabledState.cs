using UnityEngine;

public class SaveEnabledState : MonoBehaviour, ISaveable
{

    public bool SaveWhenActive;
    public bool OnlyCheckSelfActive;

    public int unique_id;

    public int Get_Unique_ID { get => unique_id; set{ unique_id = value; } }

    [field: SerializeField]
    public int LoadPriority { get; private set; } = 0;

    public bool Get_Should_Save {
        get 
        {
        if(DebugThisScript)
            {
                Debug.Log("Were Debugging");
            }
        if(OnlyCheckSelfActive)
        {
                return SaveWhenActive == gameObject.activeSelf;
            }
         return SaveWhenActive == gameObject.activeInHierarchy; 
         }
    }

    public bool DebugThisScript;

    public void SaveLoaded(SaveFileStruct saveFileStruct)
    {
       if(DebugThisScript)
        {
            Debug.Log($"We're debugging: {gameObject.name}");
        }
        gameObject.SetActive(SaveWhenActive);
    }

}
