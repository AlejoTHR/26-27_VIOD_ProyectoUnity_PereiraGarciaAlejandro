using TMPro;
using UnityEngine;

public class UI_PrintAmmunition : MonoBehaviour
{

    // SET PLAYER STATS AS NEW SCRIPT PLS
    [Header("------AMMO------")]
    public PlayerShootController _playerShoot; // REPLACE WITH PLAYER STATS LATER

    TextMeshProUGUI UI_AmmoText;

    private void Start()
    {
        UI_AmmoText = GetComponent<TextMeshProUGUI>();
    }
    private void Update()
    {

        string  printCurrentAmmo = _playerShoot.CurrentAmmo.ToString();
        UI_AmmoText.text = printCurrentAmmo;


    }

}
