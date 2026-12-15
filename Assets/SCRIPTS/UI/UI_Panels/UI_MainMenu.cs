using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_MainMenu : MonoBehaviour
{
    [Header("------MAIN MENU------")]
    public Image _mainPanel;
    public TextMeshProUGUI _mainTitle;
    public Button _mainPlayButton;
    public Button _mainConfigButton;
    public Button _mainCreditsButton;
    public Button _mainExitButton;

    public UI_CredtisMenu Credits;
    public UI_ConfigPanel Config;

    OnButtonClick ClickSound;

    private void Start()
    {
        Cursor.lockState = CursorLockMode.None;

        ClickSound = GetComponent<OnButtonClick>();

        _mainPlayButton.onClick.AddListener(ClickSound.PlayButtonSound);
        _mainConfigButton.onClick.AddListener(ClickSound.PlayButtonSound);
        _mainCreditsButton.onClick.AddListener(ClickSound.PlayButtonSound);
        _mainExitButton.onClick.AddListener(ClickSound.PlayButtonSound);

    }
    public void OnMainCreditsButtonPress()
    {

        _mainPanel.gameObject.SetActive(false);

        Credits._creditsPanel.gameObject.SetActive(true);
    }
    public void OnMainConfigButtonPress()
    {
        Config.lastPanelOpen = _mainPanel;

        _mainPanel.gameObject.SetActive(false);

        Config._configPanel.gameObject.SetActive(true);
    }
    public void OnMainPlayButtonPress()
    {
        Manager_Scene.Instance.NextLevel();
    }
    public void OnMainExitButtonPress()
    {
        Application.Quit();
    }
}
