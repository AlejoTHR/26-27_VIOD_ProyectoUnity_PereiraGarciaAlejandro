using TMPro;
using UnityEngine;

public class UI_PrintAmmunition : MonoBehaviour
{
    private void Update()
    {
        if(Manager_Game.Instance._playerShoot != null)
        {
            string printCurrentAmmo = Manager_Game.Instance._playerShoot.CurrentAmmo.ToString();
            Manager_UI.Instance._HUD._ammoCurrent.text = printCurrentAmmo;
        }

    }

}
