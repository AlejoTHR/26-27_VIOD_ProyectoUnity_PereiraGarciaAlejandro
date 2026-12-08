using TMPro;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.UI;

public class Manager_UI : MonoBehaviour
{

    [Header("-------COMPONENTS------")]
    public UI_MainMenu _MainMenu;
    public UI_CredtisMenu _CreditsMenu;
    public UI_HUD _HUD;
    public UI_PauseMenu _PauseMenu;
    public UI_ConfigPanel _ConfigMenu;


    [Header("------GENERAL------")]
    public bool IsOnMainMenu;
    public Canvas _canvas;


}
