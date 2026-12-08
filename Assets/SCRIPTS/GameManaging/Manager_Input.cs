using UnityEditor.Rendering;
using UnityEngine;

public class Manager_Input : MonoBehaviour
{
    public static Manager_Input Instance { get; private set; }
    private void Awake()
    {
        // SINGLETON SETTING
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public InputSystem_Actions input;
    public bool Look;

    private void Start()
    {
        input = new InputSystem_Actions();
        input.Enable();
        Look = true;
    }

    public void SetInput(bool active)
    {
        if (active == true) input.Enable();
        else input.Disable();
    }
    public void SetAttack(bool active)
    {
        if (active == true) input.Player.Attack.Enable();
        else input.Player.Attack.Disable();
    }
    public void SetShoot(bool active)
    {
        if (active == true) input.Player.Shoot.Enable();
        else input.Player.Shoot.Disable();
    }
    public void SetReload(bool active)
    {
        if (active == true) input.Player.Reload.Enable();
        else input.Player.Reload.Disable();
    }
    public void SetMove(bool active)
    {
        if (active == true) input.Player.Move.Enable();
        else input.Player.Move.Disable();
    }
    public void SetLook(bool active)
    {
        Look = active;
    }
    public void SetDash(bool active)
    {
        if (active == true) input.Player.Dash.Enable();
        else input.Player.Dash.Disable();
    }

    public void SetInputToPause(bool active)
    {
        if (active == true)
        {
            input.Player.Attack.Enable();
            input.Player.Shoot.Enable();
            input.Player.Reload.Enable();
            input.Player.Move.Enable();
            input.Player.Dash.Enable();
            input.Player.Jump.Enable();
            Look = active; // TRUE
        }
        else
        {
            input.Player.Attack.Disable();
            input.Player.Shoot.Disable();
            input.Player.Reload.Disable();
            input.Player.Move.Disable();
            input.Player.Dash.Disable();
            input.Player.Jump.Disable();
            Look = active; // FALSE
        }
    }

}
