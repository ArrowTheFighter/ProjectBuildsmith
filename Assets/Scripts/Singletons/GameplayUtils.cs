using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using System.Collections;
using UnityEngine.InputSystem;
using CI.PowerConsole;
using System.Linq;
using DG.Tweening;
using Steamworks;

public class GameplayUtils : MonoBehaviour
{

    [SerializeField] public Transform PlayerTransform;
    [SerializeField] public MouseLock mouseLock_script;
    [SerializeField] CinemachineInputAxisController cameraInputComponent;
    [SerializeField] public CinemachineBrain cinemachineBrain;
    //[SerializeField] public PlayerMovement playerMovement_script;
    [SerializeField] public InventoryManager inventoryManager;
    [SerializeField] GameObject PauseMenu;
    [SerializeField] GameObject[] UI_Canvases;
    [SerializeField] CanvasGroup worldCanvasGroup;
    [SerializeField] GameObject BuildNumCanvas;
    [SerializeField] Slider Main_volume_slider;
    [SerializeField] SetFrameRateLimitText[] setFrameRateLimitTexts;
    [SerializeField] public ItemPickupNotifcationScript itemPickupNotifcationScript;
    [SerializeField] public ItemPickupNotifcationScript centerScreenNotifcationScript;
    [SerializeField] PlayerAudio playerAudio;
    [Header("Crafting stations")]
    [SerializeField] CanvasGroup CraftingTableUI;
    [SerializeField] GameObject ToolCraftingUI;
    [SerializeField] GameObject SawmillCraftingUI;
    [SerializeField] GameObject AnvilCraftingUI;
    [Header("Inventory UI")]
    [SerializeField] GameObject PedistalUI;
    public event Action OnInventoryClosed;
    [Header("AnimationEvents")]
    public AnimationEvents animationEvents;
    public List<Transform> respawnPoints = new List<Transform>();
    public bool can_use_dialog = true;
    public bool DialogIsOpen;
    public bool PauseMenuIsOpen;
    float pauseMenuCooldown;
    bool open_menu;
    public bool CanPause;
    public bool CanCheat;
    public bool InMainMenu {get; private set;} = true;
    bool UI_Is_Hidden;
    public RecipeDatabase RecipeDatabase;
    public Dictionary<string, int> ItemsCrafted = new Dictionary<string, int>();
    [Header("DemoEndScreen")]
    public GameObject EndScreenUI;
    public GameObject EndScreenDefaultButton;

    [Header("CollectAllGemsScreen")]
    public GameObject CollectAllGemsScreenUI;
    public GameObject CollectAllGemsScreenButton;

    [Header("MainMenuDefault")]
    public GameObject MainMenuDemoScreenButton;

    [Header("Crafting Recipe Displays")]
    public List<CraftingTableRecipeDisplay> craftingTableRecipeDisplays = new List<CraftingTableRecipeDisplay>();

    public event Action OnStartMoveToMainMenu;

    [Header("Rose target debug")]
    [SerializeField] GameObject RoseTargetObject;


    void Awake()
    {

        bool canCheat = false;

#if UNITY_EDITOR
        // Automatically true if running inside the Unity Editor
        canCheat = true;
#else
    // Check command-line arguments when running a standalone build
    string[] args = System.Environment.GetCommandLineArgs();
    foreach (string arg in args)
    {
        if (arg.Equals("-enableCheats", System.StringComparison.OrdinalIgnoreCase))
        {
            canCheat = true;
            break;
        }
    }
#endif

        CanCheat = canCheat;



        ScriptRefrenceSingleton.OnScriptLoaded += SetupBinds;
        OnStartMoveToMainMenu += OnSceneReload;
        Reset();
        RecipeDatabase = Resources.Load<RecipeDatabase>("Recipes/RecipeDatabase");
        foreach(var recipe in RecipeDatabase.recipes)
        {
            recipe.BuildPattern();
        }
        StartCoroutine(InitalFade());

        ScriptRefrenceSingleton.instance.gameSettings.OnVsyncChanged += SetVsync;
        ScriptRefrenceSingleton.instance.gameSettings.OnAntiAliasingChanged += SetAntiAliasing;
        ScriptRefrenceSingleton.instance.gameSettings.OnRenderScaleChanged += SetRenderScale;
        ScriptRefrenceSingleton.instance.gameSettings.OnFramerateCapChanged += SetFramerateCap;

        if (canCheat)
        {
            PowerConsole.Initialise();

            PowerConsole.CommandEntered += CommandCheck;
        }
        
        worldCanvasGroup.alpha = 0;

        //PowerConsole.OpenCloseHotkeys = new List<KeyCode> { KeyCode.LeftControl,KeyCode.BackQuote};
        foreach(var textScript in setFrameRateLimitTexts)
        {
            ScriptRefrenceSingleton.instance.gameSettings.OnSettingsInitalized += textScript.SetTextInital;
            ScriptRefrenceSingleton.instance.gameSettings.OnFramerateCapChanged += textScript.SetText;
        }

    }

    void SetupBinds()
    {
        ScriptRefrenceSingleton.OnScriptLoaded -= SetupBinds;

        ScriptRefrenceSingleton.instance.gameplayInput.playerInput.actions["console"].performed += ToggleConsole;
        ScriptRefrenceSingleton.instance.gameplayInput.playerInput.actions["consoleUI"].performed += ToggleConsole;

        ScriptRefrenceSingleton.instance.gameplayInput.playerInput.actions["hidebuild"].performed += ToggleBuildNum;

        ScriptRefrenceSingleton.instance.gameplayInput.playerInput.actions["HideUI"].performed += ToggleUIInputAction;
    }

    void OnSceneReload()
    {
        ScriptRefrenceSingleton.instance.gameplayInput.playerInput.actions["console"].performed -= ToggleConsole;
        ScriptRefrenceSingleton.instance.gameplayInput.playerInput.actions["consoleUI"].performed -= ToggleConsole;

        ScriptRefrenceSingleton.instance.gameplayInput.playerInput.actions["hidebuild"].performed -= ToggleBuildNum;
        ScriptRefrenceSingleton.instance.gameplayInput.playerInput.actions["HideUI"].performed -= ToggleUIInputAction;


        PowerConsole.CommandEntered -= CommandCheck;

        DOTween.Clear(true);
    }

    void ToggleBuildNum(InputAction.CallbackContext context)
    {
        BuildNumCanvas.SetActive(!BuildNumCanvas.activeInHierarchy);
    }

    public void SetInMainMenu(bool isInMainMenu)
    {
        InMainMenu = isInMainMenu;
    }

    void OnEnable()
    {
        Application.logMessageReceived += HandleLog;
    }

    void OnDisable()
    {
        Application.logMessageReceived -= HandleLog;
    }
    
    void HandleLog(string logString, string stackTrace, LogType logType)
    {
        PowerConsole.Log(LogLevel.Information, logString);
    }

    void ToggleConsole(InputAction.CallbackContext context)
    {
        if (!PowerConsole.IsVisible)
        {
            OpenMenu();
        }
        else
        {
            CloseMenu();
        }
        PowerConsole.IsVisible = !PowerConsole.IsVisible;
    }

    void CommandCheck(object sender, CommandEnteredEventArgs args)
    {
        print(args.Command);
        string[] arguments = args.Command.Split(" ");
        if (arguments.Length <= 0) return;

        switch (arguments[0].ToLower())
        {
            case "giveitem":
                if (arguments.Length > 2)
                {
                    int amountAdded = add_items_to_inventory(arguments[1], int.Parse(arguments[2]));
                    if (amountAdded == -1)
                    {
                        Debug.Log($"Failed to add items for id {arguments[1]}");
                    }
                }
                else if (arguments.Length > 1)
                {
                    int amountAdded = add_items_to_inventory(arguments[1], 1);
                    if(amountAdded == -1)
                    {
                        Debug.Log($"Failed to add items for id {arguments[1]}");
                    }
                }
                break;
            case "settime":
                if (arguments.Length > 1)
                {
                    ScriptRefrenceSingleton.instance.timeManager.SetTime(float.Parse(arguments[1]));
                }
                break;
            case "enablecheats":
                CanCheat = !CanCheat;
                if (CanCheat)
                {
                    PowerConsole.Log(LogLevel.Information, "Cheating enabled");
                }
                else
                {
                    PowerConsole.Log(LogLevel.Information, "Cheating disabled");
                }
                break;
            case "unlockrecipe":
                if(arguments.Length > 1)
                {
                    UnlockRecipe(arguments[1]);
                }
                break;
            case "printinfo":
                if(arguments.Length > 1)
                {
                    switch (arguments[1])
                    {
                        case "itemdata":
                            if(arguments.Length > 2)
                            {
                                ItemData itemData = GetItemDataByID(arguments[2]);
                                if (itemData == null) return;
                                PowerConsole.Log(LogLevel.Information, $"id: {itemData.item_id} - name:{itemData.item_name} - item prefab: {itemData.item_prefab_obj}");
                                if(ItemsCrafted.ContainsKey(itemData.item_id))
                                    PowerConsole.Log(LogLevel.Information, $"crafted amount: {ItemsCrafted[itemData.item_id]}");
                            }
                        break;
                    }
                }
                break;
            case "clear":
                PowerConsole.Clear();
                break;
            case "timescale":
                if (arguments.Length > 1)
                {
                    Time.timeScale = float.Parse(arguments[1]);
                }
                break;
            case "unlockgrindrail":
                if(PlayerTransform.TryGetComponent(out SaveGrindRailAbility saveGrindRailAbility))
                {
                    saveGrindRailAbility.AddGrindRailAbility(true);
                    Debug.Log("Unlocking grind rail ability");
                }
                break;
            case "showrosetarget":
                RoseTargetObject.GetComponent<MeshRenderer>().enabled = !RoseTargetObject.GetComponent<MeshRenderer>().enabled;
            break;
            case "setflag":
                FlagManager.Set_Flag(arguments[1]);
                Debug.Log($"Setting flag [{arguments[1]}] to true");
            break;
        }
        // string id = callback.Args["-i"];
        // int amount = int.Parse(callback.Args["-a"]);
        // add_items_to_inventory(id, amount);
    }

    void Reset()
    {
        can_use_dialog = true;
        DialogIsOpen = false;
        PauseMenuIsOpen = false;
        open_menu = false;
        UI_Is_Hidden = false;
    }

    void Start()
    {
        Invoke("InitalFade", 0.5f);
        // -- Reset Flags --
        FlagManager.wipe_flag_list();
        //cameraInputComponent = playerMovement_script.transform.GetComponentInChildren<CinemachineInputAxisController>();
        //AudioListener.volume = Main_volume_slider.value;

       
        inventoryManager.OnInventoryUpdated += gemScreenCheck;
        // if (MainMenuDemoScreenButton != null)
        // {
        //     ScriptRefrenceSingleton.instance.uIInputHandler.ClosedMenu();
        //     ScriptRefrenceSingleton.instance.uIInputHandler.defaultButton = MainMenuDemoScreenButton;
        //     ScriptRefrenceSingleton.instance.uIInputHandler.OpenedMenu();
        // }

        
    }
    IEnumerator InitalFade()
    {
        yield return null;
        FadeUIToBlack fadeUIToBlack = GetComponent<FadeUIToBlack>();
        fadeUIToBlack.SetToBlack();
        yield return new WaitForSecondsRealtime(0.5f);
        fadeUIToBlack.Fade_From_Black();
    }

    void gemScreenCheck()
    {
        if (get_item_holding_amount("gem") >= 20)
        {
            CollectAllGemsScreenUI.SetActive(true);
            OpenMenu();
            ScriptRefrenceSingleton.instance.uIInputHandler.ClosedMenu();
            ScriptRefrenceSingleton.instance.uIInputHandler.defaultButton = CollectAllGemsScreenButton;
            ScriptRefrenceSingleton.instance.uIInputHandler.OpenedMenu();
        }
    }

    public void SetVsync(bool value)
    {
        QualitySettings.vSyncCount = value ? 1 : 0;
    }

    public void SetFramerateCap(int value)
    {
        Application.targetFrameRate = value;
    }

    void ToggleUIInputAction(InputAction.CallbackContext context)
    {
        ToggleUI();
    }

    public void ToggleUI()
    {
        if (UI_Is_Hidden)
        {
            ShowUI();
        }
        else
        {
            HideUI();
        }
        UI_Is_Hidden = !UI_Is_Hidden;
    }


    public void SetAntiAliasing(bool value)
    {
        var urpAsset = (UniversalRenderPipelineAsset)GraphicsSettings.currentRenderPipeline;
        if (urpAsset != null)
        {
            urpAsset.msaaSampleCount = value ? 4 : 1;
        }
    }

    public void SetRenderScale(float value)
    {
        var urpAsset = (UniversalRenderPipelineAsset)GraphicsSettings.currentRenderPipeline;
        if (urpAsset != null)
        {
            urpAsset.renderScale = Mathf.Clamp(value, 0.1f, 1f);
        }
    }

    public void SetCanPause(bool value)
    {
        CanPause = value;
    }

    public bool OpenDialogMenu()
    {
        if (PauseMenuIsOpen) return false;
        DialogIsOpen = true;
        OpenMenu();
        return true;
    }

    public bool CloseDialogMenu()
    {
        //if (PauseMenuIsOpen) return false;
        DialogIsOpen = false;
        CloseMenu();
        return true;
    }

    public bool GetOpenMenu()
    {
        return open_menu;
    }

    public void OpenInventoryUI(InventroyTypes inventroyType)
    {
        switch (inventroyType)
        {
            case InventroyTypes.Pedistal:

                inventoryManager.OpenInventory();
                PedistalUI.SetActive(true);
                OpenMenu();
                break;
        }
    }

    public void SetSawmillProgressBar(float progress)
    {
        SawmillCraftingUI.GetComponentInChildren<Slider>().value = progress;
    }

    void EnableCraftingTableUI()
    {
        CraftingTableUI.gameObject.SetActive(true);
        CraftingTableUI.alpha = 1;
        CraftingTableUI.blocksRaycasts = true;
        CraftingTableUI.interactable = true;
    }

    void DisableCraftingTableUI()
    {
        CraftingTableUI.alpha = 0;
        CraftingTableUI.blocksRaycasts = false;
        CraftingTableUI.interactable = false;
        CraftingTableUI.gameObject.SetActive(false);
        OnInventoryClosed?.Invoke();
    }

    public void ToggleCraftingMenu(CraftingStationTypes stationType)
    {
        switch (stationType)
        {
            case CraftingStationTypes.Tool:
                if (ToolCraftingUI.activeInHierarchy)
                {
                    CloseCraftingMenu(stationType);
                }
                else
                {
                    OpenCraftingMenu(stationType);
                }
                break;
        }
    }



    public void OpenCraftingMenu(CraftingStationTypes stationType)
    {
        CloseAllCraftingMenus();
        switch (stationType)
        {
            case CraftingStationTypes.Tool:
                inventoryManager.OpenInventory();
                EnableCraftingTableUI();
                ToolCraftingUI.SetActive(true);
                OpenMenu();
                break;
            case CraftingStationTypes.Anvil:
                inventoryManager.OpenInventory();
                EnableCraftingTableUI();
                AnvilCraftingUI.SetActive(true);
                OpenMenu();
                break;
            case CraftingStationTypes.Sawmill:
            case CraftingStationTypes.Furnace:
            case CraftingStationTypes.StoneCutter:
                inventoryManager.OpenInventory();
                EnableCraftingTableUI();
                SawmillCraftingUI.SetActive(true);
                OpenMenu();
                break;
        }
    }
    public void CloseCraftingMenu(CraftingStationTypes stationType)
    {
        switch (stationType)
        {
            case CraftingStationTypes.Tool:
                inventoryManager.CloseInventory();
                DisableCraftingTableUI();
                ToolCraftingUI.SetActive(false);
                CloseMenu();
                break;
            case CraftingStationTypes.Sawmill:
                inventoryManager.CloseInventory();
                DisableCraftingTableUI();
                SawmillCraftingUI.SetActive(false);
                CloseMenu();
                break;
        }
    }

    public void CloseAllCraftingMenus()
    {
        DisableCraftingTableUI();
        ToolCraftingUI.SetActive(false);
        SawmillCraftingUI.SetActive(false);
        AnvilCraftingUI.SetActive(false);
        PedistalUI.SetActive(false);
    }


    public void OpenMenu()
    {
        if(ScriptRefrenceSingleton.instance.uIInputHandler.currentScheme == "Keyboard&Mouse")
        {
            mouseLock_script.Release_Mouse();
        }
        cameraInputComponent.enabled = false;
        ScriptRefrenceSingleton.instance.gameplayInput.SwitchToUI();
        //playerMovement_script.can_control_player = false;
        open_menu = true;
        ScriptRefrenceSingleton.instance.uIInputHandler.OpenedMenu();
    }

    public void CloseMenu()
    {
        if (!open_menu) return;
        mouseLock_script.Capture_Mouse();
        ScriptRefrenceSingleton.instance.gameplayInput.SwitchToGameplay();
        cameraInputComponent.enabled = true;
        //playerMovement_script.can_control_player = true;
        open_menu = false;
        ScriptRefrenceSingleton.instance.uIInputHandler.ClosedMenu();
    }

    public void Freeze_Player(bool release_mouse = false)
    {
        if (release_mouse) mouseLock_script.Release_Mouse();
        cameraInputComponent.enabled = false;
        //playerMovement_script.can_control_player = false;
    }

    public void HideUI()
    {
        foreach (GameObject obj in UI_Canvases)
        {
            if (obj.GetComponent<CanvasGroup>() != null)
            {
                obj.GetComponent<CanvasGroup>().alpha = 0;
            }
            else
            {
                obj.SetActive(false);

            }
        }
    }

    public void ShowUI()
    {
        foreach (GameObject obj in UI_Canvases)
        {
            if (obj.GetComponent<CanvasGroup>() != null)
            {
                obj.GetComponent<CanvasGroup>().alpha = 1;
            }
            else
            {
                obj.SetActive(true);

            }
        }
    }

    public void Unfreeze_Player()
    {
        mouseLock_script.Capture_Mouse();
        cameraInputComponent.enabled = true;
        //playerMovement_script.can_control_player = true;
    }

    public void set_can_use_dialog(bool can_use)
    {
        can_use_dialog = can_use;
    }

    public void OpenEndScreen()
    {
        PauseMenuIsOpen = true;
        EndScreenUI.SetActive(true);
        OpenMenu();
        ScriptRefrenceSingleton.instance.uIInputHandler.ClosedMenu();
        ScriptRefrenceSingleton.instance.uIInputHandler.defaultButton = EndScreenDefaultButton;
        ScriptRefrenceSingleton.instance.uIInputHandler.OpenedMenu();

        Invoke("OpenDemoEndScreenDelay", 0.1f);
    }

    void OpenDemoEndScreenDelay()
    {
        OpenMenu();
        Time.timeScale = 0;
    }

    public void CloseDemoEndScreen()
    {
        PauseMenuIsOpen = false;
        CloseMenu();
        EndScreenUI.SetActive(false);
        Time.timeScale = 1;
        ScriptRefrenceSingleton.instance.uIInputHandler.ClosedMenu();
    }

    public bool OpenPauseMenu()
    {
        if (!CanPause) return false;
        if (DialogIsOpen) return false;
        PauseMenuIsOpen = true;
        PauseMenu.SetActive(true);
        PauseMenu.GetComponent<PauseMenu>().OpenMainScreen();
        OpenMenu();
        Time.timeScale = 0;



        pauseMenuCooldown = Time.realtimeSinceStartup + 0.1f;
        return true;
    }


    public void ClosePauseMenu()
    {
        PauseMenuIsOpen = false;
        CloseMenu();
        PauseMenu.SetActive(false);
        Time.timeScale = 1;
        pauseMenuCooldown = Time.realtimeSinceStartup + 0.1f;

    }

    public void Toggle_Pause_Menu()
    {

        if (Time.realtimeSinceStartup < pauseMenuCooldown) return;
        if (DialogIsOpen) return;

        if (PauseMenu.activeInHierarchy)
        {
            var pauseMenu = PauseMenu.GetComponent<PauseMenu>();

            if (pauseMenu != null && pauseMenu.IsSettingsScreenOpen())
            {
                pauseMenu.CloseSettingsWithBackButton();
                return;
            }
        }

        if (open_menu && CanPause)
        {
            CloseAllCraftingMenus();
            inventoryManager.CloseInventory();
            ClosePauseMenu();
            return;
        }
        if (PauseMenu.activeInHierarchy)
        {
            ClosePauseMenu();
        }
        else
        {
            OpenPauseMenu();
        }
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public void MoveToMainMenu()
    {
        ScriptRefrenceSingleton.is_ready = false;
        OnStartMoveToMainMenu?.Invoke();
        CanPause = true;
        PauseMenuIsOpen = false;
        CloseMenu();

        Scene currentScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(currentScene.name);
    }


    public void SetMainVolume(System.Single vol)
    {
        AudioListener.volume = vol;
    }

    public void add_respawn_point(Transform point)
    {
        respawnPoints.Add(point);
    }

    public Transform get_closest_respawn_point(Vector3 pos)
    {
        if (respawnPoints.Count <= 0)
        {
            print("No respawn points");
            return null;
        }
        Transform closest_point = respawnPoints[0];
        foreach (Transform point in respawnPoints)
        {
            if (Vector3.Distance(point.position, pos) < Vector3.Distance(closest_point.position, pos))
            {
                closest_point = point;
            }
        }

        return closest_point;
    }

    public void Move_Player_To_Closest_Respawn_Point()
    {
        Transform respawn_point = get_closest_respawn_point(PlayerTransform.position);
        if (respawn_point == null) return;
        Time.timeScale = 1;
        ClosePauseMenu();
        //TODO \/ \/ \/
        //playerMovement_script.Set_Player_Position(respawn_point.position + Vector3.up * 1);
    }

    public ItemData GetItemDataByID(string item_id)
    {
        ItemData[] allItems = Resources.LoadAll<ItemData>("ItemData");
        foreach (var data in allItems)
        {
            if (data.item_id == item_id)
            {
                return data;
            }
        }
        return null;
    }

    public void UnlockRecipe(string recipe_id)
    {
        if (!inventoryManager.AddUnlockedRecipe(recipe_id)) return;

        CraftingRecipeData recipeData = GetRecipeDataByID(recipe_id);
        if (recipeData == null) return;
        ItemData itemData = GetItemDataByID(recipeData.recipe_output_id);
        if (itemData == null) return;

        ShowCustomNotif($"{itemData.item_name} Recipe Unlocked");
        
    }
    
    public CraftingRecipeData GetRecipeDataByID(string id)
    {
        var recipe = RecipeDatabase.recipes.FirstOrDefault(item => item.recipe_id == id);
        return recipe;
    }

    public int GetItemCraftedAmount(string item_id)
    {
        if (ItemsCrafted.ContainsKey(item_id))
        {
            return ItemsCrafted[item_id];
        }
        return 0;
    }


    public void AddItemCraftedAmount(string item_id, int amount)
    {
        if (ItemsCrafted.ContainsKey(item_id))
        {
            ItemsCrafted[item_id] += amount;
        }
        else
        {
            ItemsCrafted[item_id] = amount;
        }
        inventoryManager.QuestsObjectiveCheck();
    }

    public int get_item_holding_amount(string item_id)
    {
        //return inventoryItems.GetItemAmount(item_id);
        int specialItemAmount = inventoryManager.GetSpecialItemAmount(item_id);
        if (specialItemAmount != -1) return specialItemAmount;
        return inventoryManager.getAmountOfItemByID(item_id);
    }

    public int add_items_to_inventory(string item_id, int amount, bool show_notif = true, bool playSound = false)
    {
        //inventoryItems.AddToItemAmount(item_id, amount);
        ItemData itemData = GetItemDataByID(item_id);
        if (itemData == null) return -1;
        int loosePiece = inventoryManager.AddItemToInventory(itemData, amount);
        if (loosePiece >= amount) return -1;
        if (show_notif)
        {
            itemPickupNotifcationScript.ShowItem(itemData, amount);
        }
        else if (playSound)
        {
            itemPickupNotifcationScript.PlayNotificationSound();
        }
        // TODO FIX THIS
        if (item_id == "gold_coin")
        {
            ScriptRefrenceSingleton.instance.spinningCoin.SpeedUp();
        }
        return loosePiece;
    }

    //TODO
    public void remove_items_from_inventory(string item_id, int amount)
    {
        //add_items_to_inventory(item_id, -amount, false);
        inventoryManager.removeItemsByID(item_id, amount);
    }

    public void Play_Audio_On_Player(int audio_id, float volume = 1f, float pitch = 1f)
    {
        playerAudio.PlayClip(audio_id, volume, pitch);
    }

    public void ShowCustomNotif(string custom_text, float duration = 4)
    {
        itemPickupNotifcationScript.ShowCustomText(custom_text, duration);
    }

    public void ShowCustomNotifCenter(string custom_text, float duration = 4)
    {
        centerScreenNotifcationScript.ShowCustomText(custom_text, duration);
    }

    public void PlayerDropItem(string item_id, int item_amount)
    {
        ItemData itemData = GetItemDataByID(item_id);
        GameObject spawned_item = Instantiate(itemData.item_pickup_object, PlayerTransform.position + Vector3.up * 1.5f + PlayerTransform.forward, Quaternion.identity);
        spawned_item.GetComponent<ItemPickup>().amount = item_amount;
        Rigidbody spawned_item_rigidbody = spawned_item.GetComponent<Rigidbody>();
        spawned_item_rigidbody.useGravity = true;
        Vector3 direction = PlayerTransform.forward;
        direction = new Vector3(direction.x + UnityEngine.Random.Range(-0.25f, 0.25f), 1f, direction.z + UnityEngine.Random.Range(-0.25f, 0.25f));
        float spawn_force = 5;
        spawned_item_rigidbody.linearVelocity = direction.normalized * spawn_force;
        if (GetComponent<AudioSource>() != null)
        {
            //GetComponent<AudioSource>().PlayOneShot(finished_sound, finished_sound_volume);
        }
    }

    public static void DrawDebugBox(Vector3 center, Vector3 size, Quaternion rotation, Color color)
    {
        Vector3 half = size * 0.5f;

        // Local corners of a unit cube
        Vector3[] localCorners = new Vector3[8]
        {
        new Vector3(-half.x, -half.y, -half.z),
        new Vector3( half.x, -half.y, -half.z),
        new Vector3( half.x, -half.y,  half.z),
        new Vector3(-half.x, -half.y,  half.z),
        new Vector3(-half.x,  half.y, -half.z),
        new Vector3( half.x,  half.y, -half.z),
        new Vector3( half.x,  half.y,  half.z),
        new Vector3(-half.x,  half.y,  half.z),
        };

        // Apply rotation and translate to center
        for (int i = 0; i < localCorners.Length; i++)
            localCorners[i] = center + rotation * localCorners[i];

        // Bottom face
        Debug.DrawLine(localCorners[0], localCorners[1], color);
        Debug.DrawLine(localCorners[1], localCorners[2], color);
        Debug.DrawLine(localCorners[2], localCorners[3], color);
        Debug.DrawLine(localCorners[3], localCorners[0], color);

        // Top face
        Debug.DrawLine(localCorners[4], localCorners[5], color);
        Debug.DrawLine(localCorners[5], localCorners[6], color);
        Debug.DrawLine(localCorners[6], localCorners[7], color);
        Debug.DrawLine(localCorners[7], localCorners[4], color);

        // Vertical edges
        Debug.DrawLine(localCorners[0], localCorners[4], color);
        Debug.DrawLine(localCorners[1], localCorners[5], color);
        Debug.DrawLine(localCorners[2], localCorners[6], color);
        Debug.DrawLine(localCorners[3], localCorners[7], color);
    }

    public void ShowCraftingTableRecipeGuide(string recipe_id)
    {
        foreach (CraftingRecipeData recipeData in RecipeDatabase.recipes)
        {
            if (recipeData.recipe_id == recipe_id)
            {
                foreach (CraftingTableRecipeDisplay display in craftingTableRecipeDisplays)
                {
                    if (recipeData.stationType == display.craftingStationType)
                    {
                        display.ShowRecipe(recipe_id);    
                    }    
                }
            }
        }
    }

}
