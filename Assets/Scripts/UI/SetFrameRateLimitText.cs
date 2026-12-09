using TMPro;
using UnityEngine;

public class SetFrameRateLimitText : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI framerateLimitText;
    [SerializeField] string textPrefix;

    public void SetTextInital()
    {
        framerateLimitText.text = $"{textPrefix} {ScriptRefrenceSingleton.instance.gameSettings.settingsContainer.FramerateCap}";
    }

    public void SetText(int value)
    {
        framerateLimitText.text = $"{textPrefix} {value}";
    }
}
