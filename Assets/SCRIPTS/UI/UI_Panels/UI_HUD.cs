using System.Xml.Schema;
using TMPro;
using UnityEditor.ShaderGraph;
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


    public void SetTextAmmo(int value, Color color)
    {
        _ammoCurrent.text = value.ToString();
        _ammoCurrent.color = color;
    }
    public void SetTextAmmountBlank(int value)
    {
        _diceAmountBlank.text = value.ToString();
    }
    public void SetTextAmmountFie(int value)
    {
        _diceAmountFire.text = value.ToString();
    }


}
