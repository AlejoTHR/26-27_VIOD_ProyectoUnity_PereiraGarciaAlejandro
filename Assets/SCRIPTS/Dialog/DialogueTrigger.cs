using System.Collections;
using UnityEngine;

public class Tutorial : MonoBehaviour
{
    public bool hasMoved_A;
    public bool hasMoved_S;
    public bool hasMoved_D;
    public bool hasMoved_W;
    public bool hasJumped;
    public bool Tutorial1;
    public bool Tutorial2;

    public bool StepMoveCompleted;

    public DialogueClass[] TUTORIAL_Steps;

    public void StartTutorialMove()
    {
        Manager_Dialog.Instance.StartDialogue(TUTORIAL_Steps[0]);
    }
    public void StartTutorialAim()
    {
        Manager_Dialog.Instance.StartDialogue(TUTORIAL_Steps[1]);
    }

    private void Start()
    {
        Cursor.lockState = CursorLockMode.None;
        StartTutorialMove();
    }

    private void Update()
    {
        if(!Tutorial1)
        {
            CheckMoves();
        }
    }

    public void ReloadDice()
    {

    }

    public void CheckAim()
    {
        if (Manager_Input.Instance.input.Player.Jump.WasPressedThisFrame())
        {
            Tutorial2 = true;
        }
    }

    public void CheckMoves()
    {
        if (Manager_Input.Instance.input.Player.Move.ReadValue<Vector2>().x < 0) hasMoved_A = true;
        if (Manager_Input.Instance.input.Player.Move.ReadValue<Vector2>().x > 0) hasMoved_D = true;
        if (Manager_Input.Instance.input.Player.Move.ReadValue<Vector2>().y > 0) hasMoved_S = true;
        if (Manager_Input.Instance.input.Player.Move.ReadValue<Vector2>().y > 0) hasMoved_W = true;
        if (Manager_Input.Instance.input.Player.Jump.WasPressedThisFrame()) hasJumped = true;

        if (hasMoved_A && hasMoved_S && hasMoved_D && hasMoved_W && hasJumped)
        {
            hasMoved_A = false;
            hasMoved_D = false;
            hasMoved_S = false;
            hasMoved_W = false;
            hasJumped = false;
            Tutorial1 = true;
        }
    }

}
