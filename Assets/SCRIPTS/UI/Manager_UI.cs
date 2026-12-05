using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Manager_UI : SingletonClass
{

    [Header("------GENERAL------")]
    public bool IsPaused = false;
    public Canvas _canvas;
    [Header("------HUD COMPONENTS------")]
    public Image _panelHUD;
    public TextMeshProUGUI _scope;
    public Image _ammoPanel;
    public TextMeshProUGUI _ammoCurrent;
    public TextMeshProUGUI _diceAmount;
    public RawImage _dicePanel;

    [Header("------PAUSE COMPONENTS------")]
    public Image _pausePanel;
    public TextMeshProUGUI _pauseText;
    public Button _resumeButton;
    public Button _configButton;

    [Header("------CONFIG COMPONENTS------")]
    public Image _configPanel;
    public TextMeshProUGUI _configText;
    public Button _exitConfigButton;



    // INPUT //
    InputSystem_Actions _input;
    [Header("------PLAYER DISBALE------")]
    public PlayerCharacter _playerControl;
    public PlayerShootController _playerShoot;
    public PlayerCameraRotationXAxis _playerCameraX;
    public PlayerCameraRotationYAxis _playerCameraY;

    private void Start()
    {
        _input = new InputSystem_Actions();
        _input.Enable();

        // SET HUD
        _pausePanel.gameObject.SetActive(false);
        _configPanel.gameObject.SetActive(false);

        _panelHUD.enabled = true;
    }
    
    private void Update()
    {
        if (_input.Player.Pause.WasPressedThisFrame())
        {

            if (!IsPaused){
                IsPaused = true;
                PauseGame();
            }else {
                IsPaused = false;
                OnResumeButtonPress();
            }
        }
    }

    public void PauseGame()
    {
        Time.timeScale = 0f;

        _pausePanel.gameObject.SetActive(true);

        // DISABLE PLAYER CHARACTER INPUT //
        _playerControl.enabled = false;
        _playerShoot.enabled = false;
        _playerCameraX.enabled = false;
        _playerCameraY.enabled = false;

    }

    // BUTTON PRESSES //
    #region Pause Panel
    public void OnResumeButtonPress()
    {
        Time.timeScale = 1f;

        _pausePanel.gameObject.SetActive(false);

        // ENABLE PLAYER CHARACTER INPUT //
        _playerControl.enabled = true;
        _playerShoot.enabled = true;
        _playerCameraX.enabled = true;
        _playerCameraY.enabled = true;

    }

    public void OnConfigButtonPress()
    {
        _pausePanel.gameObject.SetActive(false);

        _pausePanel.gameObject.SetActive(true);

    }
    #endregion

    #region Config Panel
    public void OnExitConfigPress()
    {
        _configPanel.gameObject.SetActive(false);

        _pausePanel.gameObject.SetActive(true);

    }
    #endregion


}
