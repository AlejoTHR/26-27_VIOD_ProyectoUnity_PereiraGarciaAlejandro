using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Rendering;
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
    [Header("------CAMERA CONFIG COMPONENTS------")]
    public Toggle _toggleInvertX;
    public Toggle _toggleInvertY;
    public Slider _sliderSensibilityX;
    public Slider _sliderSensibilityY;

    [Header("------SHOOTING CONFIG DEFF------")]
    public bool onlyReloadEmptyDeff;
    [Header("------SHOOTING CONFIG COMPONENTS------")]
    public Toggle _toggleReloadEmpty;

    [Header("------AUDIO CONFIG COMPONENTS------")]
    public float audioMultiplier;
    public AudioMixer _Mixer;
    public Slider _SliderAudioMaster;
    public Slider _SliderAudioSFX;
    public Slider _SliderAudioMusic;
    [Header("------AUDIO CONFIG DEFF------")]
    public float _AudioMasterDeff;
    public float _AudioSFXDeff;
    public float _AudioMusicDeff;


    private void Start()
    {

        // SETS FUNCTION LISTENERS TO OnValueChange EDITOR EVENTS
        _sliderSensibilityX.onValueChanged.AddListener(OnSliderSensibilityX);
        _sliderSensibilityY.onValueChanged.AddListener(OnSliderSensibilityY);


        _toggleInvertX.onValueChanged.AddListener(OnInvertCameraX);
        _toggleInvertY.onValueChanged.AddListener(OnInvertCameraY);

        _toggleReloadEmpty.onValueChanged.AddListener(OnOnlyReloadEmpty);

        _SliderAudioMaster.onValueChanged.AddListener(SetMixerMaster);
        _SliderAudioMusic.onValueChanged.AddListener(SetMixerMusic);
        _SliderAudioSFX.onValueChanged.AddListener(SetMixerSFX);



        // LOAD ALL PREVIOUS CHANGES
        LoadPreferences();

    }

    #region CAMERA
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

    #endregion

    #region RELOAD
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
    #endregion

    #region AUDIO
    public void SetMixerMaster(float volume)
    {
        _Mixer.SetFloat("master", Mathf.Log10(volume) * 20);
        PlayerPrefs.SetFloat("master", Mathf.Log10(volume) * 20);
    }
    public void SetMixerMusic(float volume)
    {
        _Mixer.SetFloat("music", Mathf.Log10(volume) * 20);
        PlayerPrefs.SetFloat("music", Mathf.Log10(volume) * 20);
    }
    public void SetMixerSFX(float volume)
    {
        _Mixer.SetFloat("sfx", Mathf.Log10(volume) * 20);
        PlayerPrefs.SetFloat("sfx", Mathf.Log10(volume) * 20);
    }

    #endregion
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

        float MasterVolume = PlayerPrefs.GetFloat("master");
        PlayerPrefs.SetFloat("master", MasterVolume);
        _SliderAudioMaster.value = Mathf.Pow(10, MasterVolume / 20f);

        float MusicVolume = PlayerPrefs.GetFloat("music");
        PlayerPrefs.SetFloat("music", MusicVolume);
        _SliderAudioMusic.value = Mathf.Pow(10, MusicVolume / 20f);

        float SFXVolume = PlayerPrefs.GetFloat("sfx");
        PlayerPrefs.SetFloat("sfx", SFXVolume); 
        _SliderAudioSFX.value = Mathf.Pow(10, SFXVolume / 20f);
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

        _SliderAudioMaster.value = _AudioMasterDeff;
        PlayerPrefs.SetFloat("master", Mathf.Log10(_AudioMasterDeff) * 20);

        _SliderAudioMusic.value = _AudioMusicDeff;
        PlayerPrefs.SetFloat("music", Mathf.Log10(_AudioMusicDeff) * 20 );

        _SliderAudioSFX.value = _AudioSFXDeff;
        PlayerPrefs.SetFloat("sfx", Mathf.Log10(_AudioSFXDeff) * 20 );

    }




}
