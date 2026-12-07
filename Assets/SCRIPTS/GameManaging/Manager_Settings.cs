using UnityEngine;
using UnityEngine.UI;

public class Manager_Settings : MonoBehaviour
{
    public static Manager_Settings Instance { get; private set; }
    private void Awake()
    {
        // SINGLETON SETTING
        if (Instance != null && Instance != this)
        {
            Destroy(this);
        }
        else Instance = this;
        DontDestroyOnLoad(gameObject);
    }
    private void Start()
    {
        OnSliderSensibilityX();
        OnSliderSensibilityY();
    }

    [Header("------CAMERA CONFIG------")]
    public bool invertCameraX;
    public bool invertCameraY;

    public float sensibilityMultiplier;
    [Range(0.01f,1f)]
    public float sensibilityX;
    [Range(0.01f, 1f)]
    public float sensibilityY;
    public Toggle _toggleInvertX;
    public Toggle _toggleInvertY;
    public Slider _sliderSensibilityX;
    public Slider _sliderSensibilityY;

    [Header("------SHOOTING CONFIG------")]
    public bool onlyReloadEmpty;
    public Toggle _toggleReloadEmpty;

    // [Header("------AUDIO SETTINGS------")]

    public void OnInvertCameraX()
    {
        invertCameraX = _toggleInvertX.isOn;
    }
    public void OnInvertCameraY()
    {
        invertCameraY = _toggleInvertY.isOn;
    }
    public void OnOnlyReloadEmpty()
    {
        onlyReloadEmpty = _toggleReloadEmpty.isOn;
    }
    public void OnSliderSensibilityX()
    {
        sensibilityX = _sliderSensibilityX.value * sensibilityMultiplier;
    }
    public void OnSliderSensibilityY()
    {
        sensibilityY = _sliderSensibilityY.value * sensibilityMultiplier;
    }
    public void OnSetDeffaults()
    {
        _toggleReloadEmpty.isOn = false;
        _toggleInvertX.isOn = false;
        _toggleInvertY.isOn = false;
        _sliderSensibilityX.value = 7f;
        _sliderSensibilityY.value = 7f;
    }




}
