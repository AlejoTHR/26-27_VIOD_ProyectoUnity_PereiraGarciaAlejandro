using UnityEngine;
[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(CapsuleCollider))]
public class PlayerCharacter : CharacterClass
{

    // GET INPUT SYSTEM
    public InputSystem_Actions _input;
    // PRIVATE COMPONENTS //
    Rigidbody _rb;
    CapsuleCollider _cpslClldr;
    GroundedDetection _GroundDetetction;

    [Header("-----PLAYER MOVEMENT------")]
    public float BackWalkSpeedMultiplier = 0.5f;
    public float SideWalkSpeedMultiplier = 0.75f;

    [Header("-----JUM DETECTION TIMER------")]
    public float groundDetectionTimer;
    public float groundDetectionTimerMax;


    private void Start()
    {
        // ENABLE INPUT SYSTEM
        _input = new InputSystem_Actions();
        _input.Enable();

        // GET COMPONENTES
        _rb = GetComponent<Rigidbody>();
        _cpslClldr = GetComponent<CapsuleCollider>();

        _GroundDetetction = GetComponent<GroundedDetection>();

    }
    public override Vector3 Movement(){

        // READ PLAYER INPUT AND APLY SPEED
        Vector3 inputDir = _input.Player.Move.ReadValue<Vector2>() * WalkingSpeed;
        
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
        if (_input.Player.Jump.WasPressedThisFrame() && _GroundDetetction.Grounded)
        { 
            // VERTICAL FORCE
            _rb.AddForce(Vector3.up * JumpForce);

            // JUMP COUNT
            JumpCount++;
        }

    }

    private void Update(){
        if (_GroundDetetction) JumpCount = 0;
        Jump();
    }

    private void FixedUpdate(){
        transform.position += Movement();
    }

}
