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
        // FORCE SET HUD
        _pausePanel.gameObject.SetActive(false);
        _configPanel.gameObject.SetActive(false);
        _panelHUD.gameObject.SetActive(true);
    }
    
    public void Pause()
    {
        if (_input.Player.Pause.WasPressedThisFrame())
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

    private void Update()
    {
        Pause();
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

        Cursor.lockState = CursorLockMode.None;
    }
    public void UnPauseGame()
    {
        Time.timeScale = 1f;

        _pausePanel.gameObject.SetActive(false);
        _configPanel.gameObject.SetActive(false);

        // DISABLE PLAYER CHARACTER INPUT //
        _playerControl.enabled = true;
        _playerShoot.enabled = true;
        _playerCameraX.enabled = true;
        _playerCameraY.enabled = true;

        Cursor.lockState = CursorLockMode.Locked;
    }


    // BUTTON PRESSES //
    #region Pause Panel
    public void OnResumeButtonPress()
    {
        Time.timeScale = 1f;
        Debug.Log("RESUME PRESSED");
        _pausePanel.gameObject.SetActive(false);

        // ENABLE PLAYER CHARACTER INPUT //
        _playerControl.enabled = true;
        _playerShoot.enabled = true;
        _playerCameraX.enabled = true;
        _playerCameraY.enabled = true;

        Cursor.lockState = CursorLockMode.Locked;
    }

    public void OnConfigButtonPress()
    {
        Debug.Log("CONFIG PRESSED");

        _configPanel.gameObject.SetActive(true);

        _pausePanel.gameObject.SetActive(false);


    }
    #endregion

    #region Config Panel
    public void OnExitConfigPress()
    {
        Debug.Log("EXIT CONFIG PRESSED");

        _configPanel.gameObject.SetActive(false);

        _pausePanel.gameObject.SetActive(true);

    }
    public void OnDefffaultsPress()
    {
        Debug.Log("EXIT CONFIG PRESSED");
        ConfigManager.Instance.OnSetDeffaults();
    }

    #endregion


}
