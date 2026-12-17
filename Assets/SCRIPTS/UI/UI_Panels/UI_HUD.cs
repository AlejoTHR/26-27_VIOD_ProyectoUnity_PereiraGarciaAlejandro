using System.Xml.Schema;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_HUD : MonoBehaviour
{

    [Header("------HUD COMPONENTS------")]
    public Image _panelHUD;
    public TextMeshProUGUI _scope;
    public Image _ammoPanel;
    public TextMeshProUGUI _ammoCurrent;
    public TextMeshProUGUI _diceAmountBlank;
    public TextMeshProUGUI _diceAmountFire;
    public RawImage _dicePanel;
    public Image _NextBulletPanel;

    public float regluarFont;
    public float smallFont;


    public void SetTextAmmo(int value, Color color)
    {
        _ammoCurrent.text = value.ToString();
        _ammoCurrent.color = color;
    }
    public void SetTextAmmountBlank(int value)
    {
        if(value > 9)
        {
            _diceAmountBlank.fontSize = smallFont;
        }
        _diceAmountBlank.fontSize = regluarFont;

        _diceAmountBlank.text = value.ToString();
    }
    public void SetTextAmmountFie(int value)
    {
        if (value > 9)
        {
            _diceAmountFire.fontSize = smallFont;
        }
        _diceAmountFire.fontSize = regluarFont;

        _diceAmountFire.text = value.ToString();
    }


}
