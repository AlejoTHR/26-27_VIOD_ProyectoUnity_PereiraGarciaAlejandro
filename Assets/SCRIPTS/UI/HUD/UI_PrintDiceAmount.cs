using TMPro;
using UnityEngine;

public class UI_PrintDiceAmount : MonoBehaviour
{

    public UI_HUD HUD;
    public Manager_Game GameManager;

    private void Start()
    {
        HUD = GetComponent<UI_HUD>();
    }
    private void Update()
    {

        if (Manager_Game.Instance.Player != null)
        {
            HUD._diceAmount.text = GameManager._playerDices.dicePouch.Count.ToString();
        }


    }

}
