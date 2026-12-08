using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCameraRotationYAxis : MonoBehaviour
{

    // GETS THE CAMERA//

    [Header("------Camera Rotation Y AXIS------")]
    private float MousePosY;
    private float AngleMin = -60;
    private float AngleMax = 60;
    public Transform _cameraTrsfm;

    private void Update()
    {
        // GET MOUSE POSITION * SENSITIVITY
        // LEVER CONTROL
        if (PlayerPrefs.GetInt("OnInvertCameraY") == 0) MousePosY += -Mouse.current.delta.ReadValue().y * PlayerPrefs.GetFloat("OnSliderSensibilityY");

        else if(PlayerPrefs.GetInt("OnInvertCameraY") == 1) MousePosY += Mouse.current.delta.ReadValue().y * PlayerPrefs.GetFloat("OnSliderSensibilityY");


    }

    public void MoveCameraX()
    {
        if (Manager_Input.Instance.Look)
        {
            // CLAMPS MOUSE Y VALUES BETWEEN MAX AND MIN
            MousePosY = Mathf.Clamp(MousePosY, AngleMin, AngleMax);

            // ROTATES CAMERA
            _cameraTrsfm.localEulerAngles = new Vector3(MousePosY, _cameraTrsfm.localEulerAngles.y, 0);
        }
    }
    private void LateUpdate()
    {
        MoveCameraX();
    }
}
