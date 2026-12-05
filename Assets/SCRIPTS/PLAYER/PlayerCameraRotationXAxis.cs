using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCameraRotationXAxis : MonoBehaviour
{
    // GOES ON PLAYER //
    // GET INPUT SYSTEM
    public InputSystem_Actions _input;

    [Header("------Camera Rotation X AXIS------")]
    private float MousePosX;
    void Start()
    {
        // ENABLE INPUT SYSTEM
        _input = new InputSystem_Actions();
        _input.Enable();
    }

    void Update()
    {
        // GET MOUSE POSITION
        // LEVER CONTROL
        if (!ConfigManager.Instance.invertCameraX)        
        MousePosX = Mouse.current.delta.ReadValue().x * ConfigManager.Instance.sensibilityX;
        // REGULAR CONTROL
        else MousePosX = -Mouse.current.delta.ReadValue().x * ConfigManager.Instance.sensibilityX;

    }
    private void LateUpdate()
    {
        // CAMERA ROTATION RELATIVE TO "MousePosX" AND Y AXIS ROTATION
        transform.Rotate(new Vector3(0, MousePosX, 0));
    }


}

