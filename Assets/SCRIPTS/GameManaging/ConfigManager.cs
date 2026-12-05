using System.Runtime.ExceptionServices;
using UnityEngine;

public class ConfigManager : SingletonClass
{
    [Header("------CAMERA CONFIG------")]
    public bool invertCameraX;
    public bool invertCameraY;

    public float sensibilityX;
    public float sensibilityY;
    [Header("------SHOOTING CONFIG------")]
    public bool onlyReloadEmpty;

   // [Header("------AUDIO SETTINGS------")]

}
