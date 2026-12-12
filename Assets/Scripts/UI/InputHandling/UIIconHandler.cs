using System;
using TMPro;
using UnityEngine;
using System.Text.RegularExpressions;
using UnityEngine.InputSystem;
using Steamworks;
using Unity.VisualScripting;
using EasyTextEffects.Editor.MyBoxCopy.Extensions;

public class UIIconHandler : MonoBehaviour
{
    public IconDatabase iconDatabase;
    public TextMeshProUGUI[] TextBoxes;
    public TMP_SpriteAsset KeyboardIcons;
    public TMP_SpriteAsset PS4Icons;

    public Action InputDeviceChanged;
    public string CurrentControlDevice = "Keyboard";
    string currentControlScheme = "Keyboard&Mouse";
    public string OverrideDevice;

   

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ScriptRefrenceSingleton.instance.uIInputHandler.OnSchemeChange += UpdateTextBoxesIcons;
        //InputSystem.onEvent += DeviceChanged;
        ScriptRefrenceSingleton.instance.gameplayInput.playerInput.onActionTriggered += DeviceChanged;
    }

    void DeviceChanged(InputAction.CallbackContext context)
    {
        if (context.phase == InputActionPhase.Performed && context.control != null)
        {
            //Debug.Log($"Device changed: {context.control.device.name}");
            if (CurrentControlDevice != context.control.device.name)
            {
                CurrentControlDevice = context.control.device.name;
                InputDeviceChanged?.Invoke();
                Debug.Log($"Current Control Device changed. New device = {CurrentControlDevice}");
            }
        }
    }

    void UpdateTextBoxesIcons(string scheme)
    {
        currentControlScheme = scheme;
        InputDeviceChanged?.Invoke();
        // switch (scheme)
        // {
        //     case "Keyboard&Mouse":
        //         SetTextBoxesToUseIconSet(KeyboardIcons);
        //         break;
        //     case "Gamepad":
        //         SetTextBoxesToUseIconSet(PS4Icons);
        //         break;
        // }
    }

    void SetTextBoxesToUseIconSet(TMP_SpriteAsset set)
    {
        foreach (TextMeshProUGUI textMesh in TextBoxes)
        {
            textMesh.spriteAsset = set;
        }
    }

    public string FormatText(string rawText)
    {
        if (string.IsNullOrEmpty(rawText)) return rawText;
        switch (currentControlScheme)
        {
            case "Keyboard&Mouse":
                foreach (var iconEntry in iconDatabase.icons)
                {
                    //rawText = rawText.Replace($"<icon={iconEntry.Action_Name}>", $"<sprite name={iconEntry.Icon_Name}>");
                    rawText = Regex.Replace(
                        rawText,
                        $@"<icon={Regex.Escape(iconEntry.Action_Name)}>",  // pattern
                        $"<sprite name={iconEntry.Icon_Name}>",            // replacement
                        RegexOptions.IgnoreCase                           // ignore case
                    );
                }
                break;
            case "Gamepad":
                foreach (var iconEntry in iconDatabase.icons)
                {

                    string iconText = iconEntry.Xbox_Icon_Name;

                    string lower = CurrentControlDevice.ToLower();

                    if(!OverrideDevice.IsNullOrEmpty() )
                    {
                        Debug.Log("override device was not null");
                        lower = OverrideDevice.ToLower();
                    }
                    

                    //print($" current control deveice: {CurrentControlDevice}");

                    if (lower.Contains("playstation") || lower.Contains("dualshock") || lower.Contains("duelsense"))
                    {
                        iconText = iconEntry.Playstation_Icon_Name;
                    }
                    else if (lower.Contains("steamdeck"))
                    {
                        iconText = iconEntry.SteamDeck_Icon_Name;
                    }
                    else if (lower.Contains("xinput"))
                    {
                        
                        if(SteamUtils.IsRunningOnSteamHardware() == ESteamHardwareType.k_ESteamHardwareTypeSteamDeck)
                        {
                            iconText = iconEntry.SteamDeck_Icon_Name;
                        }
                        else
                        {
                            iconText = iconEntry.Xbox_Icon_Name;
                        }
                    }
                    else if (lower.Contains("xbox"))
                    {
                        iconText = iconEntry.Xbox_Icon_Name;
                    }
                    else if (lower.Contains("switch"))
                    {
                        iconText = iconEntry.Switch_Icon_Name;
                    }
                    rawText = Regex.Replace(
                        rawText,
                        $@"<icon={Regex.Escape(iconEntry.Action_Name)}>",  // pattern
                        $"<sprite name={iconText}>",            // replacement
                        RegexOptions.IgnoreCase                           // ignore case
                    );
                }
                break;
        }

        rawText = Regex.Replace(
        rawText,
        @"<itemamount=([a-zA-Z0-9_]+)>",  // e.g. <itemamount=plank>
        match =>
        {
            string itemId = match.Groups[1].Value.ToLower();

            // Replace this with your actual item lookup logic
            int amount = ScriptRefrenceSingleton.instance.gameplayUtils.get_item_holding_amount(itemId);

            return amount.ToString();
        },
        RegexOptions.IgnoreCase
    );
    
        return rawText;
    }
}
