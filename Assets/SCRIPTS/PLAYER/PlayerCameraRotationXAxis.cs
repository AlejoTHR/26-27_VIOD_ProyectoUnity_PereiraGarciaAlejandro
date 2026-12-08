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

        if (PlayerPrefs.GetInt("OnInvertCameraX") == 0)  MousePosX = Mouse.current.delta.ReadValue().x * PlayerPrefs.GetFloat("OnSliderSensibilityX");

        else if(PlayerPrefs.GetInt("OnInvertCameraX") == 1) MousePosX = -Mouse.current.delta.ReadValue().x * PlayerPrefs.GetFloat("OnSliderSensibilityY");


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

