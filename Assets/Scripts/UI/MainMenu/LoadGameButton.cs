using TMPro;
using UnityEngine;

public class LoadGameButton : MonoBehaviour
{
    [SerializeField] string safeFileID;
    [SerializeField] TextMeshProUGUI buttonText;
    [SerializeField] string noFileText;
    [SerializeField] string fileExistsText;
    const string text_prefix = "<font-weight=500>";

    
    public void UpdateText()
    {
        if(ScriptRefrenceSingleton.instance.saveLoadManager.CheckIfFileExists(safeFileID))
        {
            buttonText.text = text_prefix + fileExistsText;
        }else
        {
            buttonText.text = text_prefix + noFileText;
        }
    }
    
}
