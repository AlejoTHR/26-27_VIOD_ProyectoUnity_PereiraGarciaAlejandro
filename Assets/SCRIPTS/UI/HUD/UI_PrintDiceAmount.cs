using TMPro;
using UnityEngine;

public class UI_PrintDiceAmount : MonoBehaviour
{
    private void Update()
    {
        if(Manager_Game.Instance._playerDices != null)
        {
            string printCurrentAmmo = Manager_Game.Instance._playerDices.dicePouch.Count.ToString();
            Manager_UI.Instance._HUD._diceAmount.text = printCurrentAmmo;
        }


    }

}
