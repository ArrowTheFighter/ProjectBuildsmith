using UnityEngine;
using DG.Tweening;
using UnityEngine.Events;
using System.Collections.Generic;
using System;
using UnityEngine.InputSystem;
using System.Collections;
using Unity.Mathematics;

public class RepairStructure : MonoBehaviour, IInteractable, ISaveable
{

    public string PROMPT;
    public string INTERACTION_PROMPT => PROMPT;

    public GameObject FinishedStructure;
    public GameObject HologramStructure;

    public item_requirement[] itemsRequired;
    [HideInInspector] public item_requirement[] itemsRequiredDisplay;
    public item_requirement[] required_items => itemsRequiredDisplay;
    public Action<float> requiredItemPercentUpdated;

    public List<Item_Check> added_items = new List<Item_Check>();

    public bool CInteract = true;
    public bool CanInteract { get => CInteract; set { CInteract = value; } }

    bool isInteracting;
    bool runningCoroutine;
    public float AddItemsDelay = 0.2f;
    float currentItemDelay;

    public bool is_repaired = false;

    public float ScaleInDuration = 0.9f;
    public Ease ScaleInEase = Ease.OutExpo;
    public Vector3 scaleInSize;
    public float ScaleOutDuration = 0.3f;
    public Ease ScaleOutEase = Ease.InOutExpo;
    public Vector3 scaleOutSize;

    public string flag_name;
    [SerializeField] UnityEvent RepairEvent;
    [SerializeField] UnityEvent OnLoadSkipEvent;

    public int Get_Unique_ID { get => unique_id; set { unique_id = value; } }
    public bool EnableOnLoad;
    public int unique_id;
    [field: SerializeField]
    public int LoadPriority { get; private set; } = 0;

    public bool Get_Should_Save { get => is_repaired; }

    Interactor last_interactor;
    bool loadOnAwake;
    public Action onFinished;
    public Action onSkipLoad;

    [Header("particles")]
    int currentItemParticles;
    public GameObject ParticleForceField;
    public Collider ParticleKillTrigger;
    public ParticleSystem starParticle;
    public GameObject itemGatheredParticle;
    public Action<Collider, GameObject, RepairStructure> OnSpawnMaterialParticle;
    public Action SpawnedStar;

    [Header("Audio")]
    public AudioCollection[] StarParticleAudio;

    public bool DebugThisScript;

    void Awake()
    {
        if(DebugThisScript)
        {
            //Debug.Log($"We are debugging: {gameObject.name}");
        }
        if (loadOnAwake)
        {
            StartCoroutine(LoadStructure());
            loadOnAwake = false;
        } 
    }

    public void Initalize()
    {
        itemsRequiredDisplay = new item_requirement[itemsRequired.Length];
        for (int i = 0; i < itemsRequired.Length; i++)
        {
            itemsRequiredDisplay[i] = new item_requirement
            {
                item_id = itemsRequired[i].item_id,
                item_name = itemsRequired[i].item_name,
                item_amount = itemsRequired[i].item_amount
            };
        }
        foreach (var item_req in itemsRequired)
        {
            Item_Check item_check = new Item_Check();
            item_check.item_id = item_req.item_id;
            item_check.current_amount = 0;
            item_check.required_amount = item_req.item_amount;
            added_items.Add(item_check);
        }

        ScriptRefrenceSingleton.instance.gameplayInput.playerInput.actions["Interact"].canceled += StopInteract;
        ScriptRefrenceSingleton.instance.gameplayUtils.OnStartMoveToMainMenu += UnBindInputs;
    }

    public void SetCanInteract(bool can)
    {
        CInteract = can;
    }

    void UnBindInputs()
    {
        ScriptRefrenceSingleton.instance.gameplayInput.playerInput.actions["Interact"].canceled -= StopInteract;
        ScriptRefrenceSingleton.instance.gameplayUtils.OnStartMoveToMainMenu -= UnBindInputs;
    }

    void LostInteractor()
    {
        if (last_interactor != null)
        {
            last_interactor.InteractorLostAllInteractions -= LostInteractor;
        }
        disableIsInteracting();
    }

    void StopInteract(InputAction.CallbackContext context)
    {

        disableIsInteracting();
    }
    
    void disableIsInteracting()
    {
        if (last_interactor != null)
        {
            if (last_interactor.TryGetComponent(out AddMaterialParticleManager component))
            {
                OnSpawnMaterialParticle -= component.SpawnParticle;
            }
        }
            if (isInteracting)
        {
            isInteracting = false;
        }
    }

    public bool Interact(Interactor interactor)
    {
        if (!CInteract) return false;
        if (interactor.TryGetComponent(out AddMaterialParticleManager particleManager))
        {
            if(!particleManager.CanUseThisField(ParticleForceField))
            {
                return false;
            }
        }
        currentItemDelay = AddItemsDelay;
        last_interactor = interactor;
        last_interactor.InteractorLostAllInteractions += LostInteractor;
        isInteracting = true;
        if(interactor.TryGetComponent(out AddMaterialParticleManager component))
        {
            component.SetActiveForceField(ParticleForceField);
            OnSpawnMaterialParticle += component.SpawnParticle;
        }
        if (!runningCoroutine)
            StartCoroutine(RepairCoroutine());

        return true;
    }

    IEnumerator RepairCoroutine()
    {
        if (runningCoroutine) yield break;
        runningCoroutine = true;
        while (isInteracting)
        {
            // bool allItemsComplete = true;
            // for (int i = 0; i < added_items.Count; i++)
            // {
            //     if (added_items[i].current_amount < added_items[i].required_amount)
            //     {
            //         allItemsComplete = false;
            //         break;
            //     }
            // }

            // if (allItemsComplete && !is_repaired)
            // {
            //     is_repaired = true;
            //     Invoke(nameof(ScaleInStructure), 0.75f);
            //     isInteracting = false; // stop loop
            //     break;
            // }
            for (int i = 0; i < added_items.Count; i++)
            {
                // if (added_items[i].current_amount >= added_items[i].required_amount)
                // {

                //     if (i >= added_items.Count)
                //     {
                //         if (is_repaired) break;
                //         is_repaired = true;
                //         Invoke(nameof(ScaleInStructure), 0.75f);
                //         break;
                //     }
                //     continue;
                // }
                if (added_items[i].current_amount >= added_items[i].required_amount) continue;
                if (ScriptRefrenceSingleton.instance.gameplayUtils.get_item_holding_amount(added_items[i].item_id) > 0)
                {
                    itemsRequiredDisplay[i].item_amount--;
                    added_items[i].current_amount++;
                    requiredItemPercentUpdated?.Invoke(CalculateProgressPercentage(itemsRequired, itemsRequiredDisplay));
                    ScriptRefrenceSingleton.instance.gameplayUtils.remove_items_from_inventory(added_items[i].item_id, 1);

                    ItemData itemData = ScriptRefrenceSingleton.instance.gameplayUtils.GetItemDataByID(added_items[i].item_id);
                    if (itemData != null && itemData.item_pickup_object != null)
                    {
                        if (itemData.item_pickup_object.transform.childCount > 0)
                        {
                            OnSpawnMaterialParticle?.Invoke(ParticleKillTrigger, itemData.item_pickup_object.transform.GetChild(0).gameObject, this);
                            currentItemParticles++;
                        }

                    }

                    // if (particleKillOnEnterTrigger != null && ParticleKillTrigger != null)
                    // {


                    //         //particleKillOnEnterTrigger.LaunchParticle(itemData.item_prefab_obj, ParticleKillTrigger);
                    // }
                    currentItemDelay = Mathf.Max(currentItemDelay - 0.015f, 0.075f);
                    break;
                }
                else
                {
                    continue;
                }
            }

            bool allItemsComplete = true;
            for (int i = 0; i < added_items.Count; i++)
            {
                if (added_items[i].current_amount < added_items[i].required_amount)
                {
                    allItemsComplete = false;
                    break;
                }
            }

            if (allItemsComplete && !is_repaired)
            {
                is_repaired = true;
                StartCoroutine(waitForParticlesToFinish());
                isInteracting = false; // stop loop
                break;
            }

            yield return new WaitForSeconds(currentItemDelay);
        }
        runningCoroutine = false;
    }
    
    IEnumerator waitForParticlesToFinish()
    {   
        while (currentItemParticles > 0)
        {
            yield return null;
        }
        Invoke(nameof(ScaleInStructure), 0.25f);
    }

    public void SpawnStartParticle(Vector3 position, ParticleKillOnEnterTrigger particleKillOnEnterTrigger)
    {
        particleKillOnEnterTrigger.OnParticleEnter -= SpawnStartParticle;
        currentItemParticles--;
        if (starParticle == null) return;
        starParticle.transform.position = position;
        starParticle.Play();
        SpawnedStar?.Invoke();
        if (StarParticleAudio.Length > 0)
            ScriptRefrenceSingleton.instance.soundFXManager.PlayAllSoundCollection(transform, StarParticleAudio);
        Instantiate(itemGatheredParticle, position, quaternion.identity);
    }
    
    public void AssignFlag()
    {
        if (flag_name != "" && flag_name != null)
        {
            FlagManager.Set_Flag(flag_name);
        }
    }


    public void ScaleInStructure()
    {
        onFinished?.Invoke();
        AssignFlag();
        if(HologramStructure != null)
        {
            HologramStructure.transform.DOScale(Vector3.zero, 0.2f).OnComplete(() => { HologramStructure.SetActive(false); });
        }

        if (FinishedStructure != null)
            FinishedStructure.SetActive(true);
            
        RepairEvent?.Invoke();
        if (RepairEvent.GetPersistentEventCount() > 0) return;
        
        if (FinishedStructure != null)
        {
            Sequence sequence = DOTween.Sequence();
            sequence.Append(
                FinishedStructure.transform.DOScale(scaleInSize, ScaleInDuration).SetEase(ScaleInEase))
                .Append(
                    FinishedStructure.transform.DOScale(scaleOutSize, ScaleOutDuration).SetEase(ScaleOutEase));
        }
        
        gameObject.SetActive(false);
    }

    IEnumerator LoadStructure()
    {

        yield return new WaitForSeconds(1f);
        //onFinished?.Invoke();
        if(DebugThisScript)
        {
            Debug.Log($"Repair script {gameObject.name} is loading it's structure", gameObject);
        }
        onSkipLoad?.Invoke();
        AssignFlag();
        is_repaired = true;
        //HologramStructure.SetActive(false);
        if (FinishedStructure != null)
            FinishedStructure.SetActive(true);


        OnLoadSkipEvent?.Invoke();
        //Debug.Log($"Calling OnLoadSkipEvent on {gameObject.name}",gameObject);
        // if (RepairEvent.GetPersistentEventCount() <= 0)
        //     FinishedStructure.transform.localScale = scaleOutSize;
        // else
        //     RepairEvent?.Invoke();
        gameObject.SetActive(false);
    }

    public void SaveLoaded(SaveFileStruct saveFileStruct)
    {
        if(DebugThisScript)
        {
            Debug.Log("We debuggin");
        }
        if (!gameObject.activeSelf)
            if(!EnableOnLoad)
                loadOnAwake = true;
            else
            {
                gameObject.SetActive(true);
                StartCoroutine(LoadStructure());
            }
        else
            if(!gameObject.activeInHierarchy)
            {
                if (!EnableOnLoad)
                    loadOnAwake = true;
                else
                {
                    gameObject.SetActive(true);
                    StartCoroutine(LoadStructure());
                }
            }else
            {

                StartCoroutine(LoadStructure());
            }
    }

    public static float CalculateProgressPercentage(item_requirement[] starting, item_requirement[] current)
    {
        if (starting == null || current == null || starting.Length != current.Length)
            throw new ArgumentException("Arrays must be non-null and of equal length");

        float totalStart = 0f;
        float totalCurrent = 0f;

        for (int i = 0; i < starting.Length; i++)
        {
            totalStart += starting[i].item_amount;
            totalCurrent += current[i].item_amount;
        }

        if (totalStart <= 0) return 1f; // avoid divide by zero, treat as complete
        float percent = 1 - (totalCurrent / totalStart);

        // Clamp to 0-1 just in case
        return Mathf.Clamp01(percent);
    }

    public void SetDisplay()
    {
        for (int i = 0; i < added_items.Count; i++)
        {
            itemsRequiredDisplay[i].item_amount = added_items[i].required_amount - added_items[i].current_amount;
        }
    }
}

[Serializable]
public class Item_Check
{
    public string item_id;
    public int required_amount;
    public int current_amount;
}