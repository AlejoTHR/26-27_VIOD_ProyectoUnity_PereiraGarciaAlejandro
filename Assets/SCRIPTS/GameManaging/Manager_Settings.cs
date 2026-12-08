using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using static UnityEngine.Rendering.DebugUI;

public class Manager_Settings : MonoBehaviour
{
    [Header("------CAMERA CONFIG DEFF------")]
    public bool invertCameraXDeff;
    public bool invertCameraYDeff;

    public float sensibilityMultiplier;
    public float sensibilityXDeff;
    public float sensibilityYDeff;
    public Toggle _toggleInvertX;
    public Toggle _toggleInvertY;
    public Slider _sliderSensibilityX;
    public Slider _sliderSensibilityY;

    [Header("------SHOOTING CONFIG DEFF------")]
    public bool onlyReloadEmptyDeff;
    public Toggle _toggleReloadEmpty;


    private void Start()
    {
        // SETS FUNCTION LISTENERS TO OnValueChange EDITOR EVENTS
        _sliderSensibilityX.onValueChanged.AddListener(OnSliderSensibilityX);
        _sliderSensibilityY.onValueChanged.AddListener(OnSliderSensibilityY);

        _toggleInvertX.onValueChanged.AddListener(OnInvertCameraX);
        _toggleInvertY.onValueChanged.AddListener(OnInvertCameraY);

        _toggleReloadEmpty.onValueChanged.AddListener(OnOnlyReloadEmpty);

        // LOAD ALL PREVIOUS CHANGES
        LoadPreferences();
    }

    public void OnOnlyReloadEmpty(bool value)
    {
        if (value == true)
        {
            _toggleReloadEmpty.isOn = value;
            PlayerPrefs.SetInt("OnOnlyReloadEmpty", 1);
        }
        else
        {
            _toggleReloadEmpty.isOn = value;
            PlayerPrefs.SetInt("OnOnlyReloadEmpty", 0);
        }
    }
    public void OnInvertCameraX(bool value)
    {
        if(value == true)
        {
            _toggleInvertX.isOn = value;
            PlayerPrefs.SetInt("OnInvertCameraX", 1);
        }
        else
        {
            _toggleInvertX.isOn = value;
            PlayerPrefs.SetInt("OnInvertCameraX", 0);
        }
    }
    public void OnInvertCameraY(bool value)
    {
        if(value == true)
        {
            _toggleInvertY.isOn = value;
            PlayerPrefs.SetInt("OnInvertCameraY", 1);
        }
        else
        {
            _toggleInvertY.isOn = value;
            PlayerPrefs.SetInt("OnInvertCameraY", 0);
        }
    }
    public void OnSliderSensibilityX(float value)
    {
        _sliderSensibilityX.value = value;
        PlayerPrefs.SetFloat("OnSliderSensibilityX", value * sensibilityMultiplier);
    }
    public void OnSliderSensibilityY(float value)
    {
        _sliderSensibilityY.value = value;
        PlayerPrefs.SetFloat("OnSliderSensibilityY", value * sensibilityMultiplier);
    }

    public void LoadPreferences()
    {

        // SET PALYER PREFB SENSIBILITY X VALUE
        float SliderValueX = PlayerPrefs.GetFloat("OnSliderSensibilityX");
        PlayerPrefs.SetFloat("OnSliderSensibilityX", SliderValueX);
        _sliderSensibilityX.value = SliderValueX / sensibilityMultiplier;


        // SET PALYER PREFB SENSIBILITY Y VALUE
        float SlidervalueY = PlayerPrefs.GetFloat("OnSliderSensibilityY");
        PlayerPrefs.SetFloat("OnSliderSensibilityY", SlidervalueY);
        _sliderSensibilityY.value = SlidervalueY / sensibilityMultiplier;


        // SET PALYER PREFB INVERT X VALUE
        bool TogglevalueX = false;
        if (PlayerPrefs.GetInt("OnInvertCameraX") == 1)
        {
            TogglevalueX = true;
            _toggleInvertX.isOn = TogglevalueX;
            PlayerPrefs.SetInt("OnInvertCameraX", 1);
        }
        else 
        {
            TogglevalueX = false;
            _toggleInvertX.isOn = TogglevalueX;
            PlayerPrefs.SetInt("OnInvertCameraX", 0);
        }

        // SET PALYER PREFB INVERT Y VALUE
        bool TogglevalueY = false;
        if (PlayerPrefs.GetInt("OnInvertCameraY") == 1)
        {
            TogglevalueY = true;
            _toggleInvertY.isOn = TogglevalueY;
            PlayerPrefs.SetInt("OnInvertCameraY", 1);
        }
        else
        {
            TogglevalueY = false;
            _toggleInvertY.isOn = TogglevalueY;
            PlayerPrefs.SetInt("OnInvertCameraY", 0);
        }

        // SET PALYER PREFB ONLY RELOAD EMPTY VALUE
        bool ToggleReloadValue = false;
        if (PlayerPrefs.GetInt("OnOnlyReloadEmpty") == 1)
        {
            ToggleReloadValue = true;
            _toggleReloadEmpty.isOn = ToggleReloadValue;
            PlayerPrefs.SetInt("OnOnlyReloadEmpty", 1);
        }
        else
        {
            ToggleReloadValue = false;
            _toggleReloadEmpty.isOn = ToggleReloadValue;
            PlayerPrefs.SetInt("OnOnlyReloadEmpty", 0);
        }
    }

    public void SetPreferencesDeffault()
    {
        // SET PALYER PREFB SENSIBILITY X VALUE
        PlayerPrefs.SetFloat("OnSliderSensibilityX", sensibilityXDeff * sensibilityMultiplier);
        _sliderSensibilityX.value = sensibilityXDeff;


        // SET PALYER PREFB SENSIBILITY Y VALUE
        PlayerPrefs.SetFloat("OnSliderSensibilityY", sensibilityYDeff * sensibilityMultiplier);
        _sliderSensibilityY.value = sensibilityYDeff;

        // SET PALYER PREFB INVERT X VALUE
        _toggleInvertX.isOn = invertCameraXDeff;
        PlayerPrefs.SetInt("OnInvertCameraX", 0);

        // SET PALYER PREFB INVERT Y VALUE
        _toggleInvertY.isOn = invertCameraYDeff;
        PlayerPrefs.SetInt("OnInvertCameraY", 0);

        // SET PALYER PREFB ONLY RELOAD EMPTY VALUE
        _toggleReloadEmpty.isOn = onlyReloadEmptyDeff;
        PlayerPrefs.SetInt("OnOnlyReloadEmpty", 0);

        Debug.Log(_toggleInvertX.isOn + "+" + _toggleInvertY.isOn);
    }




}
