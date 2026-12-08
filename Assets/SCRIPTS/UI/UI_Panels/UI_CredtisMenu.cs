using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_CredtisMenu : MonoBehaviour
{
    [Header("------CREDITS MENU------")]
    public Image _creditsPanel;
    public TextMeshProUGUI _creditsTitle;
    public TextMeshProUGUI _creditsText;
    public Button _creditsExit;

    public UI_MainMenu Main;

    public void OnCreditExitButtonPress()
    {
        _creditsPanel.gameObject.SetActive(false);

        Main._mainPanel.gameObject.SetActive(true);
    }
}
