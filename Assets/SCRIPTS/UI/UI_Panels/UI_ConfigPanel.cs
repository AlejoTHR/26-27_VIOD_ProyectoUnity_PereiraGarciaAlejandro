using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_ConfigPanel : MonoBehaviour
{



    [Header("------CONFIG COMPONENTS------")]
    public Image _configPanel;
    public TextMeshProUGUI _configText;
    public Button _configExitButton;
    public Button _configDefaultButton;
    public Image lastPanelOpen;

    public Manager_Settings Settings_Manager;
    OnButtonClick ClickSound;

    private void Start()
    {
        ClickSound = GetComponent<OnButtonClick>();

        _configDefaultButton.onClick.AddListener(ClickSound.PlayButtonSound);
        _configExitButton.onClick.AddListener(ClickSound.PlayButtonSound);
    }


    public void OnConfigExitConfigPress()
    {
        _configPanel.gameObject.SetActive(false);

        lastPanelOpen.gameObject.SetActive(true);
    }
    public void OnConfigDefffaultsPress()
    {
        Settings_Manager.SetPreferencesDeffault();
    }
}
