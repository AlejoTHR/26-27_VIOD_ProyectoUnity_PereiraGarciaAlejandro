using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_PauseMenu : MonoBehaviour
{
    [Header("------PAUSE COMPONENTS------")]
    public Image _pausePanel;
    public TextMeshProUGUI _pauseText;
    public Button _resumeButton;
    public Button _configButton;

    public UI_ConfigPanel Config;
    public bool IsPaused = false;
    OnButtonClick ClickSound;

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        ClickSound = GetComponent<OnButtonClick>();


        _resumeButton.onClick.AddListener(ClickSound.PlayButtonSound);
        _configButton.onClick.AddListener(ClickSound.PlayButtonSound);
    }

    private void Update()
    {
        Pause();
    }

    public void Pause()
    {
        if (Manager_Input.Instance.input.Player.Pause.WasPressedThisFrame())
        {
            if (!IsPaused)
            {
                IsPaused = true;
                PauseGame();
            }
            else
            {
                IsPaused = false;
                UnPauseGame();
            }
        }
    }
    public void PauseGame()
    {
        Time.timeScale = 0f;
        Manager_Input.Instance.SetInputToPause(false);

        _pausePanel.gameObject.SetActive(true);

        Cursor.lockState = CursorLockMode.None;
    }
    public void UnPauseGame()
    {
        Time.timeScale = 1f;
        Manager_Input.Instance.SetInputToPause(true);

        _pausePanel.gameObject.SetActive(false);
        Config._configPanel.gameObject.SetActive(false);

        Cursor.lockState = CursorLockMode.Locked;
    }

    public void OnPauseResumeButtonPress()
    {
        UnPauseGame();
    }
    public void OnPauseConfigButtonPress()
    {
        Config.lastPanelOpen = _pausePanel;

        Config.lastPanelOpen.gameObject.SetActive(false);

        Config._configPanel.gameObject.SetActive(true);
    }
    public void OnPauseQuitButtonPress()
    {
        UnPauseGame();
        Manager_Scene.Instance.GoToMain();
    }


}
