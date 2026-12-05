using TMPro;
using UnityEngine;

public class UI_PrintDiceAmount : MonoBehaviour
{

    // SET PLAYER STATS AS NEW SCRIPT PLS
    [Header("------AMMO------")]
    public DiceKeep _diceKeep; // REPLACE WITH PLAYER STATS LATER

    TextMeshProUGUI UI_diceAmount;

    private void Start()
    {
        UI_diceAmount = GetComponent<TextMeshProUGUI>();
    }

    private void Update()
    {
        string printCurrentAmmo = _diceKeep.dicePouch.Count.ToString();
        UI_diceAmount.text = printCurrentAmmo;
    }

}
