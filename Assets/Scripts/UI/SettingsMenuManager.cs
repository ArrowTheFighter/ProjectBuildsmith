using UnityEngine;
using UnityEngine.UI;

public class SettingsMenuManager : MonoBehaviour
{

    [Header("Refrences")]
    [SerializeField] MainMenuManager mainMenuManager;
    [SerializeField] PauseMenu pauseMenu;

    [Header("Settings Menus")]
    public GameObject AudioMenu;
    public GameObject ControlsMenu;
    public GameObject GraphicsMenu;
    public GameObject AccessibilityMenu;

    [Header("Settings Menu Buttons")]
    public Button OpenAudioButton;
    public Button OpenControlsButton;
    public Button OpenGraphicsButton;
    public Button OpenAccessibilityButton;

    [Header("First Button in Group")]
    public Selectable AudioFirstSelectable;
    public Selectable ControlsFirstSelectable;
    public Selectable GraphicsFirstSelectable;
    public Selectable AccessibilityFirstSelectable;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    void OnEnable()
    {
        Debug.Log("Settings Menu Manger Enabled");
        OpenControlsMenu();
    }

    public void CloseAllSettingsMenus()
    {
        AudioMenu.SetActive(false);
        ControlsMenu.SetActive(false);
        GraphicsMenu.SetActive(false);
        AccessibilityMenu.SetActive(false);

        OpenAudioButton.interactable = true;
        OpenGraphicsButton.interactable = true;
        OpenControlsButton.interactable = true;
        OpenAccessibilityButton.interactable = true;
    }


    public void OpenControlsMenu()
    {
        CloseAllSettingsMenus();
        ControlsMenu.SetActive(true);
        OpenControlsButton.interactable = false;
        ScriptRefrenceSingleton.instance.uIInputHandler.ClosedMenu();
        ScriptRefrenceSingleton.instance.uIInputHandler.defaultButton = OpenGraphicsButton.gameObject;
        ScriptRefrenceSingleton.instance.uIInputHandler.OpenedMenu();

        SetAllButtonsDownNavigation(ControlsFirstSelectable);

        SetNavigation(OpenGraphicsButton,NavDirection.Left,null);
        SetNavigation(OpenGraphicsButton, NavDirection.Right, OpenAudioButton);

        SetNavigation(OpenAudioButton, NavDirection.Left, OpenGraphicsButton);
        SetNavigation(OpenAudioButton, NavDirection.Right, OpenAccessibilityButton);

        SetNavigation(OpenAccessibilityButton, NavDirection.Left, OpenAudioButton);
    }


    public void OpenGraphicsMenu()
    {
        CloseAllSettingsMenus();
        GraphicsMenu.SetActive(true);
        OpenGraphicsButton.interactable = false;
        ScriptRefrenceSingleton.instance.uIInputHandler.ClosedMenu();
        ScriptRefrenceSingleton.instance.uIInputHandler.defaultButton = OpenAudioButton.gameObject;
        ScriptRefrenceSingleton.instance.uIInputHandler.OpenedMenu();

        SetAllButtonsDownNavigation(GraphicsFirstSelectable);

        SetNavigation(OpenControlsButton, NavDirection.Right, OpenAudioButton);

        SetNavigation(OpenAudioButton, NavDirection.Left, OpenControlsButton);
        SetNavigation(OpenAudioButton, NavDirection.Right, OpenAccessibilityButton);

        SetNavigation(OpenAccessibilityButton, NavDirection.Left, OpenAudioButton);
    }


    public void OpenAudioMenu()
    {
        CloseAllSettingsMenus();
        AudioMenu.SetActive(true);
        OpenAudioButton.interactable = false;
        ScriptRefrenceSingleton.instance.uIInputHandler.ClosedMenu();
        ScriptRefrenceSingleton.instance.uIInputHandler.defaultButton = OpenAccessibilityButton.gameObject;
        ScriptRefrenceSingleton.instance.uIInputHandler.OpenedMenu();

        SetAllButtonsDownNavigation(AudioFirstSelectable);

        SetNavigation(OpenControlsButton, NavDirection.Right, OpenGraphicsButton);

        SetNavigation(OpenGraphicsButton, NavDirection.Right, OpenAccessibilityButton);
        SetNavigation(OpenGraphicsButton, NavDirection.Left, OpenControlsButton);

        SetNavigation(OpenAccessibilityButton, NavDirection.Left, OpenGraphicsButton);

    }

    public void OpenAccessibilityMenu()
    {
        CloseAllSettingsMenus();
        AccessibilityMenu.SetActive(true);
        OpenAccessibilityButton.interactable = false;
        ScriptRefrenceSingleton.instance.uIInputHandler.ClosedMenu();
        ScriptRefrenceSingleton.instance.uIInputHandler.defaultButton = OpenControlsButton.gameObject;
        ScriptRefrenceSingleton.instance.uIInputHandler.OpenedMenu();

        SetAllButtonsDownNavigation(AccessibilityFirstSelectable);
        
        SetNavigation(OpenControlsButton, NavDirection.Right, OpenGraphicsButton);

        SetNavigation(OpenGraphicsButton, NavDirection.Right, OpenAudioButton);
        SetNavigation(OpenGraphicsButton, NavDirection.Left, OpenControlsButton);

        SetNavigation(OpenAudioButton, NavDirection.Right, null);
        SetNavigation(OpenAudioButton, NavDirection.Left, OpenGraphicsButton);

    }

    void SetAllButtonsDownNavigation(Selectable destination)
    {
        SetNavigation(OpenAudioButton, NavDirection.Down, destination);
        SetNavigation(OpenControlsButton, NavDirection.Down, destination);
        SetNavigation(OpenGraphicsButton, NavDirection.Down, destination);
        SetNavigation(OpenAccessibilityButton, NavDirection.Down, destination);
    }

    public void BackButtonPressed()
    {
        if(ScriptRefrenceSingleton.instance.gameplayUtils.InMainMenu)
        {
            mainMenuManager.OpenMainPanel();
        }
        else
        {
            pauseMenu.OpenMainScreen();  
        }

        ScriptRefrenceSingleton.instance.gameSettings.SaveSettingsToFile();
    }

    public enum NavDirection
    {
        Up,
        Down,
        Left,
        Right
    }

    public void SetNavigation(Selectable target, NavDirection direction, Selectable destination)
    {
        Navigation nav = target.navigation;

        switch (direction)
        {
            case NavDirection.Up:
                nav.selectOnUp = destination;
                break;

            case NavDirection.Down:
                nav.selectOnDown = destination;
                break;

            case NavDirection.Left:
                nav.selectOnLeft = destination;
                break;

            case NavDirection.Right:
                nav.selectOnRight = destination;
                break;
        }

        nav.mode = Navigation.Mode.Explicit;
        target.navigation = nav;
    }
}
