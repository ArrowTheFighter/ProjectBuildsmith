using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
using System.Collections;
using System;

public class UIInputHandler : MonoBehaviour
{
    public GameObject defaultButton;

    public string currentScheme;
    PlayerInput playerInput;

    public Action<string> OnSchemeChange;

    void Start()
    {
        playerInput = ScriptRefrenceSingleton.instance.gameplayInput.playerInput;
        playerInput.onControlsChanged += ControlsChanged;
        currentScheme = "Keyboard&Mouse";
    }

    void ControlsChanged(PlayerInput input)
    {
        currentScheme = input.currentControlScheme;

        if (currentScheme == "Gamepad" && playerInput.currentActionMap.name == "UI")
        {
            //&& EventSystem.current.currentSelectedGameObject == null
            if (defaultButton != null )
            {
                EventSystem.current.SetSelectedGameObject(defaultButton);
            }
            if (ScriptRefrenceSingleton.instance.gameplayUtils.GetOpenMenu())
            {
                ScriptRefrenceSingleton.instance.gameplayUtils.mouseLock_script.Capture_Mouse();
            }
        }
        else if (currentScheme == "Keyboard&Mouse")
        {
            EventSystem.current.SetSelectedGameObject(null);
            if(ScriptRefrenceSingleton.instance.gameplayUtils.GetOpenMenu())
            {
                ScriptRefrenceSingleton.instance.gameplayUtils.mouseLock_script.Release_Mouse();
            }
        }
        OnSchemeChange?.Invoke(currentScheme);
        Debug.Log($"Controls have changed. New Scheme = {currentScheme}");

    }

    public void OpenedMenu()
    {
        if (currentScheme == "Gamepad" && defaultButton != null && EventSystem.current.currentSelectedGameObject == null)
        {
            EventSystem.current.SetSelectedGameObject(defaultButton);
        }
    }

    public void SetSelectedGameObject(GameObject gameObject)
    {
        EventSystem.current.SetSelectedGameObject(gameObject);
    }

    public void ClosedMenu()
    {
        EventSystem.current.SetSelectedGameObject(null);
    }

    void Update()
    {
        if (currentScheme == "Keyboard&Mouse")
        {
            if (Mouse.current.leftButton.wasReleasedThisFrame)
            {
                StartCoroutine(ClearSelectionNextFrame());
            }
        }
    }

    IEnumerator ClearSelectionNextFrame()
    {
        yield return null;
        EventSystem.current.SetSelectedGameObject(null);
     }

}
