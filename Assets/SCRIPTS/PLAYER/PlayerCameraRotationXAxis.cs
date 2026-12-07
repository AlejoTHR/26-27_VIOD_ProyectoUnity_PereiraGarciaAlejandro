using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCameraRotationXAxis : MonoBehaviour
{
    // GOES ON PLAYER //

    [Header("------Camera Rotation X AXIS------")]
    private float MousePosX;


    void Update()
    {
        // GET MOUSE POSITION
        // LEVER CONTROL

        if (!Manager_Settings.Instance.invertCameraX)  MousePosX = Mouse.current.delta.ReadValue().x * Manager_Settings.Instance.sensibilityX;

        else MousePosX = -Mouse.current.delta.ReadValue().x * Manager_Settings.Instance.sensibilityX;


    }
    private void LateUpdate()
    {
        if (Manager_Input.Instance.Look)
        {
            // CAMERA ROTATION RELATIVE TO "MousePosX" AND Y AXIS ROTATION
            transform.Rotate(new Vector3(0, MousePosX, 0));
        }

    }


}

