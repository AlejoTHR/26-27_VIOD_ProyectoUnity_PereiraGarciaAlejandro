using TMPro;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.UI;

public class Manager_UI : MonoBehaviour
{
    public static Manager_UI Instance { get; private set; }
    private void Awake()
    {
        // SINGLETON SETTING
        if (Instance != null && Instance != this)
        {
            Destroy(this);
        }
        else Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    [Header("-------COMPONENTS------")]
    public UI_MainMenu _MainMenu;
    public UI_CredtisMenu _CreditsMenu;
    public UI_HUD _HUD;
    public UI_PauseMenu _PauseMenu;
    public UI_ConfigPanel _ConfigMenu;


    [Header("------GENERAL------")]
    public bool IsPaused = false;
    public bool IsOnMainMenu;
    public Canvas _canvas;
    public Image lastPanelOpen;

    // INPUT //
    InputSystem_Actions _input;


    private void Start()
    {
        _input = new InputSystem_Actions();
        _input.Enable();
    }

    // IF IS IN GAME
    private void Update()
    {
        Pause();
    }
    
    #region Pause In Game
    public void Pause()
    {
        if (_input.Player.Pause.WasPressedThisFrame() && !IsOnMainMenu)
        {
            if (!IsPaused){
                IsPaused = true;
                PauseGame();
            }
            else{
                IsPaused = false;
                UnPauseGame();     
            }
        }
    }
    public void PauseGame()
    {
        Time.timeScale = 0f;
        Manager_Input.Instance.SetInputToPause(false);

        _PauseMenu._pausePanel.gameObject.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
    }
    public void UnPauseGame()
    {
        Time.timeScale = 1f;
        Manager_Input.Instance.SetInputToPause(true);

        _PauseMenu._pausePanel.gameObject.SetActive(false);

        Cursor.lockState = CursorLockMode.Locked;
    }
    #endregion
    
    #region Main Menu Panel
    public void OnMainCreditsButtonPress()
    {
        _MainMenu._mainPanel.gameObject.SetActive(false);

        _CreditsMenu._creditsPanel.gameObject.SetActive(true);
    }
    public void OnMainConfigButtonPress()
    {
        lastPanelOpen = _MainMenu._mainPanel;

        lastPanelOpen.gameObject.SetActive(false);

        _ConfigMenu._configPanel.gameObject.SetActive(true);
    }
    public void OnMainPlayButtonPress()
    {
        IsOnMainMenu = false;
        _MainMenu._mainPanel.gameObject.SetActive(false);
        _HUD._panelHUD.gameObject.SetActive(true);
        Manager_Scene.Instance.NextLevel();
    }
    public void OnMainExitButtonPress()
    {
        Application.Quit();
    }
    #endregion

    #region Credits Menu Panel
    public void OnCreditExitButtonPress()
    {
        _CreditsMenu._creditsPanel.gameObject.SetActive(false);

        _MainMenu._mainPanel.gameObject.SetActive(true);
    }
    #endregion

    #region Pause Panel
    public void OnPauseResumeButtonPress()
    {
        UnPauseGame();
    }
    public void OnPauseConfigButtonPress()
    {
        lastPanelOpen = _PauseMenu._pausePanel;

        lastPanelOpen.gameObject.SetActive(false);

        _ConfigMenu._configPanel.gameObject.SetActive(true);
    }
    public void OnPauseQuitButtonPress()
    {
        _HUD._panelHUD.gameObject.SetActive(false);
        _PauseMenu.gameObject.SetActive(false);

        IsOnMainMenu = true;
        Manager_Scene.Instance.GoToMain();
    }
    #endregion

    #region Config Panel
    public void OnConfigExitConfigPress()
    {
        _ConfigMenu._configPanel.gameObject.SetActive(false);

        lastPanelOpen.gameObject.SetActive(true);
    }
    public void OnConfigDefffaultsPress()
    {
        Manager_Settings.Instance.OnSetDeffaults();
    }

    #endregion


}
