using UnityEngine;

public class OnButtonClick : MonoBehaviour
{
    public AudioSource _AudioSource;
    public AudioClip _Sound;

    private void Start()
    {
        _AudioSource = GetComponent<AudioSource>();
    }

    public void PlayButtonSound()
    {
        _AudioSource.clip = _Sound;
        _AudioSource.Play();    
    }
}
