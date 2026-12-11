using System;
using UnityEngine;
using UnityEngine.UI;
using System.IO;
using System.Collections;
using TMPro;

public class GameSettings : MonoBehaviour
{

    private static string FilePath =>
        Path.Combine(Application.persistentDataPath, "settings.json");

    public SettingsContainer settingsContainer = new SettingsContainer();

    [Header("Accessibility Settings")]
    public Action<bool> OnScreenFlashChanged;
    public Action<bool> OnScreenShakeChanged;
    public Action<bool> OnColorBlindModeChanged;

    public Toggle[] screenFlashToggles;
    public Toggle[] screenShakeToggles;
    public Toggle[] screenColorBlindToggles;


    [Header("Control Settings")]
    public Action<float> OnCameraSensativityChanged;
    public Action<float> OnControllerCameraSensativityChanged;
    public Slider[] sensitivitySliders;
    public Slider[] controllerSensitivitySliders;

    [Header("Audio Settings")]
    public Action<float> OnMasterVolumeChanged;
    public Action<float> OnMusicVolumeChanged;
    public Action<float> OnSoundEffectsVolumeChanged;

    public Slider[] MasterVolumeSliders;
    public Slider[] MusicVolumeSliders;
    public Slider[] SoundEffectsVolumeSliders;

    [Header("Graphics Settings")]

    public Toggle[] EnableVsyncToggles;
    public Toggle[] EnableAntiAliasingToggles;
    public Toggle[] EnableCompassToggles;

    public Slider[] RenderScaleSliders;

    public TMP_Dropdown[] FullScreenDropdowns;
    public Slider[] FramerateCapSliders;

    public Action<bool> OnVsyncChanged;
    public Action<bool> OnAntiAliasingChanged;
    public Action<bool> OnEnableCompassChanged;

    public Action<float> OnRenderScaleChanged;

    public Action<int> OnFullscreenChanged;
    public Action<int> OnFramerateCapChanged;



    public Action OnSettingsInitalized;

    float startingVolume;
    // private static string screenFlashKey = "ScreenFlash";
    // private static string screenShakeKey = "ScreenShake";
    // private static string sensitivityKey = "CameraSensitivity";


    void Awake()
    {
        AudioListener.volume = 0.001f;
        StartCoroutine(fadeInAudio());
        LoadSettingsFromFile();
    }

    void Start()
    {
        startingVolume = settingsContainer.MasterVolume;
        SetMasterVolume(0);
        settingsContainer.MasterVolume = startingVolume;
        //ScreenFlashAccesibilitySetting();
        //ScreenShakeAccesibilitySetting();
        //SensitivitySetting();
        StartCoroutine(waitBeforeSettingValues());
    }

    IEnumerator fadeInAudio()
    {
        float progress = 0;
        while(progress < 3)
        {
            progress += Time.deltaTime;
            if(progress > 3)
            {
                break;
            }
            AudioListener.volume = progress / 3;
            yield return null;
        }
        AudioListener.volume = 1;
    }

    IEnumerator waitBeforeSettingValues()
    {
        yield return null;

        SetInitalSettings();
        SetUIValues();
        OnSettingsInitalized?.Invoke();
    }

    public void ResetSettingsToDefault()
    {
        settingsContainer = new SettingsContainer();
        SetInitalSettings();

        SetUIValues();
    }

    void SetUIValues()
    {
        //Accessibilitiy settings
        foreach (var t in screenFlashToggles) t.isOn = settingsContainer.ScreenFlash;
        foreach (var t in screenShakeToggles) t.isOn = settingsContainer.ScreenShake;
        foreach (var t in screenColorBlindToggles) t.isOn = settingsContainer.ColorBlindMode;

        //Control settings
        foreach (var t in sensitivitySliders) t.value = settingsContainer.CameraSensitivity;
        foreach (var t in controllerSensitivitySliders) t.value = settingsContainer.ControllerCameraSensitivity;

        //Audio settings
        foreach (var t in MasterVolumeSliders) t.value = settingsContainer.MasterVolume;
        foreach (var t in MusicVolumeSliders) t.value = settingsContainer.MusicVolume;
        foreach (var t in SoundEffectsVolumeSliders) t.value = settingsContainer.SoundEffectsVolume;

        //Graphics settings
        foreach (var t in EnableVsyncToggles) t.isOn = settingsContainer.VSync;
        foreach (var t in EnableAntiAliasingToggles) t.isOn = settingsContainer.AntiAliasing;
        foreach (var t in EnableCompassToggles) t.isOn = settingsContainer.CompassEnabled;
        foreach (var t in RenderScaleSliders) t.value = settingsContainer.RenderScale;
        foreach (var t in FullScreenDropdowns) t.value = settingsContainer.Fullscreen;
        foreach (var t in FramerateCapSliders) t.value = settingsContainer.FramerateCap;

    }

    void SetInitalSettings()
    {
        // Accessibility
        SetScreenFlashSetting(settingsContainer.ScreenFlash);
        SetScreenShakeSetting(settingsContainer.ScreenShake);
        SetColorBlindSetting(settingsContainer.ColorBlindMode);

        // Controls
        SetCameraSensitivity(settingsContainer.CameraSensitivity);
        SetCameraControllerSensitivity(settingsContainer.ControllerCameraSensitivity);

        // Audio
        SetMasterVolume(settingsContainer.MasterVolume);
        SetMusicVolume(settingsContainer.MusicVolume);
        SetSoundEffectsVolume(settingsContainer.SoundEffectsVolume);

        // Graphics
        SetVsync(settingsContainer.VSync);
        SetAntiAliasing(settingsContainer.AntiAliasing);
        SetEnableCompass(settingsContainer.CompassEnabled);
        SetRenderScale(settingsContainer.RenderScale);
        SetFramerateCap(settingsContainer.FramerateCap);
    }

    public void SetScreenFlashSetting(bool value)
    {
        settingsContainer.ScreenFlash = value;
        OnScreenFlashChanged?.Invoke(value);
        //SaveSettingsToFile();
        SetUIValues();
    }

    public void SetScreenShakeSetting(bool value)
    {
        settingsContainer.ScreenShake = value;
        OnScreenShakeChanged?.Invoke(value);
        //SaveSettingsToFile();
        SetUIValues();
    }

    public void SetColorBlindSetting(bool value)
    {
        settingsContainer.ColorBlindMode = value;
        OnColorBlindModeChanged?.Invoke(value);
        //SaveSettingsToFile();
        SetUIValues();
    }

    public void SetCameraSensitivity(float value)
    {
        settingsContainer.CameraSensitivity = value;
        OnCameraSensativityChanged?.Invoke(value);
        //SaveSettingsToFile();
        SetUIValues();
    }

    public void SetCameraControllerSensitivity(float value)
    {
        settingsContainer.ControllerCameraSensitivity = value;
        OnControllerCameraSensativityChanged?.Invoke(value);
        SetUIValues();
    }

    public void SetMasterVolume(float value)
    {
        settingsContainer.MasterVolume = value;
        OnMasterVolumeChanged?.Invoke(value);
        //SaveSettingsToFile();
        SetUIValues();
    }

    public void SetMusicVolume(float value)
    {
        settingsContainer.MusicVolume = value;
        OnMusicVolumeChanged?.Invoke(value);
        //SaveSettingsToFile();
        SetUIValues();
    }

    public void SetSoundEffectsVolume(float value)
    {
        settingsContainer.SoundEffectsVolume = value;
        OnSoundEffectsVolumeChanged?.Invoke(value);
        //SaveSettingsToFile();
        SetUIValues();
    }

    public void SetVsync(bool value)
    {
        settingsContainer.VSync = value;
        OnVsyncChanged?.Invoke(value);
        //SaveSettingsToFile();
        SetUIValues();
    }

    public void SetAntiAliasing(bool value)
    {
        settingsContainer.AntiAliasing = value;
        OnAntiAliasingChanged?.Invoke(value);
        //SaveSettingsToFile();
        SetUIValues();
    }

    public void SetEnableCompass(bool value)
    {
        settingsContainer.CompassEnabled = value;
        OnEnableCompassChanged?.Invoke(value);

        SetUIValues();
    }

    public void SetRenderScale(float value)
    {
        settingsContainer.RenderScale = value;
        OnRenderScaleChanged?.Invoke(value);
        //SaveSettingsToFile();
        SetUIValues();
    }

    public void SetFullScreen(Int32 value)
    {
        settingsContainer.Fullscreen = value;
        switch (value)
        {
            case 0:
            Screen.fullScreenMode = FullScreenMode.ExclusiveFullScreen;
            break;
            case 1:
            Screen.fullScreenMode = FullScreenMode.FullScreenWindow;
            break;
            case 2:
            Screen.fullScreenMode = FullScreenMode.Windowed;
            break;
        }

        OnFullscreenChanged?.Invoke(value);
    }

    public void SetFramerateCap(float value)
    {
        int valueAsInt = Mathf.RoundToInt(value);
        settingsContainer.FramerateCap = valueAsInt;
        OnFramerateCapChanged?.Invoke(valueAsInt);

        SetUIValues();
    }

    // void ScreenFlashAccesibilitySetting()
    // {
    //     // Load saved setting
    //     bool screenFlashDisabled = PlayerPrefs.GetInt(screenFlashKey, 0) == 1;

    //     // Apply to toggle
    //     screenFlashToggle.isOn = screenFlashDisabled;

    //     // Hook up listener
    //     screenFlashToggle.onValueChanged.AddListener((value) =>
    //     {
    //         PlayerPrefs.SetInt(screenFlashKey, value ? 1 : 0);
    //         PlayerPrefs.Save();
    //     });
    // }

    // void ScreenShakeAccesibilitySetting()
    // {
    //     // Load saved setting
    //     bool screenShakeDisabled = PlayerPrefs.GetInt(screenShakeKey, 0) == 1;

    //     // Apply to toggle
    //     screenShakeToggle.isOn = screenShakeDisabled;

    //     // Hook up listener
    //     screenShakeToggle.onValueChanged.AddListener((value) =>
    //     {
    //         PlayerPrefs.SetInt(screenShakeKey, value ? 1 : 0);
    //         PlayerPrefs.Save();
    //     });
    // }

    // void SensitivitySetting()
    // {
    //     // Load saved sensitivity (default 0.5 if none saved yet)
    //     float savedSensitivity = PlayerPrefs.GetFloat(sensitivityKey, 0.5f);

    //     // Apply to slider
    //     sensitivitySlider.value = savedSensitivity;

    //     // Apply to camera
    //     if (cameraManager != null)
    //         cameraManager.set_camera_sensitivity(savedSensitivity);

    //     // Hook up listener
    //     sensitivitySlider.onValueChanged.AddListener((value) =>
    //     {
    //         PlayerPrefs.SetFloat(sensitivityKey, value);
    //         PlayerPrefs.Save();

    //         if (cameraManager != null)
    //             cameraManager.set_camera_sensitivity(value);
    //     });
    // }


    public bool IsScreenFlashDisabled()
    {
        return settingsContainer.ScreenFlash;
        //return PlayerPrefs.GetInt(screenFlashKey, 0) == 1;
    }

    public bool IsScreenShakeDisabled()
    {
        return settingsContainer.ScreenShake;
        //return PlayerPrefs.GetInt(screenShakeKey, 0) == 1;
    }

    public bool IsColorBlindModeDisabled()
    {
        return settingsContainer.ColorBlindMode;
    }

    public void SaveSettingsToFile()
    {
        string json = JsonUtility.ToJson(settingsContainer, true); // true = pretty print
        File.WriteAllText(FilePath, json);
        Debug.Log("Saved settings to " + FilePath);
    }

    void LoadSettingsFromFile()
    {
        if (File.Exists(FilePath))
        {
            string json = File.ReadAllText(FilePath);
            settingsContainer = JsonUtility.FromJson<SettingsContainer>(json);
        }
        else
        {
            Debug.Log("No settings file found, using defaults.");
            settingsContainer = new SettingsContainer(); // default values
        }
    }

}

[Serializable]
public class SettingsContainer
{
    //Accessibility
    public bool ScreenFlash;
    public bool ScreenShake;
    public bool ColorBlindMode;

    //Controls
    public float CameraSensitivity = 0.2f;
    public float ControllerCameraSensitivity = 0.2f;

    //Sound
    public float MasterVolume = 1f;
    public float MusicVolume = 0.35f;
    public float SoundEffectsVolume = 0.35f;

    //Graphics
    public bool VSync = false;
    public bool AntiAliasing;
    public float RenderScale = 1f;
    public int Fullscreen;
    public int FramerateCap = 60;
    public bool CompassEnabled = true;
    
}