using NUnit.Framework.Constraints;
using System.Collections;
using UnityEngine;
[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(CapsuleCollider))]
public class PlayerCharacter : CharacterClass
{

    // PRIVATE COMPONENTS //
    Rigidbody rb;
    public CapsuleCollider collider;
    GroundedDetection _GroundDetetction;

    [Header("-----PLAYER MOVEMENT------")]
    public float BackWalkSpeedMultiplier = 0.5f;
    public float SideWalkSpeedMultiplier = 0.75f;

    [Header("-----JUM DETECTION TIMER------")]
    public float groundDetectionTimer;
    public float groundDetectionTimerMax;
    [Header("-----JUM DETECTION TIMER------")]
    public bool isDashing;
    public float DashForce;
    public float DashTimer;
    public float DashTimerMax;

    private void Awake()
    {
        if (Manager_Game.Instance.Player == null)
        {
            Manager_Game.Instance.Player = gameObject;
            Manager_Game.Instance._playerDices = GetComponent<DiceKeep>();
            Manager_Game.Instance._playerHealth = GetComponent<HealthSystem>();
        }
    }

    private void Start()
    {
        Manager_Input.Instance.input.Enable();

        Cursor.lockState = CursorLockMode.Locked;
        // GET COMPONENTES
        rb = GetComponent<Rigidbody>();
        collider = GetComponent<CapsuleCollider>();

        _GroundDetetction = GetComponent<GroundedDetection>();

        DashTimer = DashTimerMax;
    }
    public override Vector3 Movement(){

        // READ PLAYER INPUT AND APLY SPEED
        Vector3 inputDir = Manager_Input.Instance.input.Player.Move.ReadValue<Vector2>() * WalkingSpeed;
        
        // READ "z" AS "y"
        inputDir.z = inputDir.y;
        // "y" = 0
        inputDir.y = 0;

        //SIDEWARDS | SPEED EQUALS TO 75%
        if (inputDir.x != 0) inputDir *= SideWalkSpeedMultiplier;
        // BACKWARDS | SPEED EQUALS TO 50%
        if (inputDir.z < 0) inputDir *= BackWalkSpeedMultiplier;
       
        // SET TO LOCAL INSTEAD OF WORLD
        inputDir = transform.TransformDirection(inputDir);

        return inputDir * Time.deltaTime;
    }

    public override void Jump()
    {
        // JUMP INPUT
        if (Manager_Input.Instance.input.Player.Jump.WasPressedThisFrame() && _GroundDetetction.Grounded)
        { 
            // VERTICAL FORCE
            rb.AddForce(Vector3.up * JumpForce);

            // JUMP COUNT
            JumpCount++;
        }

    }

    public void Dash()
    {
        if (Manager_Input.Instance.input.Player.Dash.WasPressedThisFrame() && !isDashing)
        {
            // DASHING
            isDashing = true;
            // FORWARDS / ALSO WHEN STANDING STILl
            if (Movement().z > 0 || Vector3.Distance(Movement(), Vector3.zero) == 0)
            {
                rb.AddRelativeForce(Vector3.forward * DashForce);
                StartCoroutine(Dashing());
            }
        }
    }
    IEnumerator Dashing()
    {
        yield return new WaitForSeconds(DashTimerMax);
        rb.linearVelocity = Vector3.zero;
        isDashing = false;
    }


    private void Update(){
        // DETECT MOVEMENT
        if (_GroundDetetction) JumpCount = 0;
        Jump();
        Dash();

    }

    private void FixedUpdate(){
        transform.position += Movement();
    }

    private void OnDestroy()
    {
        Manager_Input.Instance.input.Player.Disable();
        Manager_Input.Instance.input.UI.Disable();

    }

}
