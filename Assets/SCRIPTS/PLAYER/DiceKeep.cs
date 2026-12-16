using System.Collections.Generic;
using UnityEngine;

public class DiceKeep : MonoBehaviour
{
    [Header("------Ammunition------")]
    public List<GameObject> dicePouch = new List<GameObject>();
    public GameObject loadedDice;
    public int DiceBlank;
    public int DiceFire;


    /// <summary>
    /// 
    ///  HACER ARRAY DE INDICES PARA EL SISTEMA DE BALAS Y RECARGAS
    /// 
    /// </summary>


    public UI_HUD HUD;
    private void Awake()
    {
        loadedDice = dicePouch[0];

    }
    private void Start()
    {
        CountDice();
        NextDice();
    }

    public void CountDice()
    {
        DiceBlank = 0;
        DiceFire = 0;

        for (int i = 0; i < dicePouch.Count; i++)
        {
            if (dicePouch[i].GetComponent<Bullet_Blank>())
            {
                DiceBlank++;
            }   
            if (dicePouch[i].GetComponent<Bullet_Fire>())
            {
                DiceFire++;
            }   
        }
        HUD.SetTextAmmountBlank(DiceBlank);
        HUD.SetTextAmmountFie(DiceFire);
    }


    public void NextDice()
    {
        if (dicePouch.Count == 0)
        {
            HUD._NextBulletPanel.rectTransform.position = HUD._dicePanel.rectTransform.position;
        }
        else if (dicePouch[0].GetComponent<Bullet_Blank>())
        {
            HUD._NextBulletPanel.rectTransform.position = HUD._diceAmountBlank.rectTransform.position;
        }
        else if (dicePouch[0].GetComponent<Bullet_Fire>())
        {
            HUD._NextBulletPanel.rectTransform.position = HUD._diceAmountFire.rectTransform.position;
        }

    }

}
