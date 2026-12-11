using System;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SaveFileItemLoader : MonoBehaviour, IPointerExitHandler
{
    [SerializeField] string saveFileID;
    [SerializeField] itemAmountGroup[] itemAmountsToShow;
    [SerializeField] Image toolImage;
    [SerializeField] LoadGameButton loadGameButton;
    [SerializeField] UnityEvent OnMouseLeaveUnityEvent;

    public void OnPointerExit(PointerEventData eventData)
    {
        Debug.Log($"Mouse left file for {saveFileID}");
        OnMouseLeaveUnityEvent?.Invoke();
    }

    public void UpdateElements()
    {
        loadGameButton.UpdateText();
        SaveFileStruct saveFileStruct = ScriptRefrenceSingleton.instance.saveLoadManager.GetSaveFileStruct(saveFileID);
        if(saveFileStruct.special_items != null)
        {
            foreach(var itemGroup in itemAmountsToShow)
            {
                bool found_item = false;
                foreach(var savedSpecialItem in saveFileStruct.special_items)
                {
                    if(savedSpecialItem.Key == itemGroup.item_id)
                    {
                        int currentAmount = savedSpecialItem.Value;
                        if(currentAmount <= 0)
                        {
                            itemGroup.groupObject.SetActive(false);
                        }
                        else
                        {
                            itemGroup.groupObject.SetActive(true);
                            itemGroup.textObject.text = $"{itemGroup.textPrefix} {currentAmount}";
                        }
                        found_item = true;
                    }
                }
                if(!found_item)
                {
                    itemGroup.groupObject.SetActive(false);
                }
            }
        }else
        {
            foreach (var itemGroup in itemAmountsToShow)
            {
                itemGroup.groupObject.SetActive(false);
            }
        }


        if(saveFileStruct.inventory_slots != null)
        {

            bool found_axe = false;
            foreach (var item in saveFileStruct.inventory_slots)
            {   
                if(!item.isEmpty)
                {
                    if(item.inventoryItemStack.ID == "rusty_axe")
                    {
                        toolImage.gameObject.SetActive(true);
                        toolImage.sprite = ScriptRefrenceSingleton.instance.gameplayUtils.GetItemDataByID("rusty_axe").item_ui_image;
                        found_axe = true;
                        break;
                    }
                    else if (item.inventoryItemStack.ID == "copper_axe")
                    {
                        toolImage.gameObject.SetActive(true);
                        toolImage.sprite = ScriptRefrenceSingleton.instance.gameplayUtils.GetItemDataByID("copper_axe").item_ui_image;
                        found_axe = true;
                        break;
                    }
                    else if (item.inventoryItemStack.ID == "iron_axe")
                    {
                        toolImage.gameObject.SetActive(true);
                        toolImage.sprite = ScriptRefrenceSingleton.instance.gameplayUtils.GetItemDataByID("iron_axe").item_ui_image;
                        found_axe = true;
                        break;
                    }
                }
            }
            if (!found_axe)
            {
                toolImage.gameObject.SetActive(false);
            }
        }else
        {
            toolImage.gameObject.SetActive(false);
        }
        
    }
}

[Serializable]
class itemAmountGroup
{
    public GameObject groupObject;
    public TextMeshProUGUI textObject;
    public string textPrefix;
    public string item_id;
}
