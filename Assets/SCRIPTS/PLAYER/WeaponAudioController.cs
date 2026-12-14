using UnityEngine;

public class WeaponAudioController : MonoBehaviour
{
    // CLIPS IN LIST HAS TO BE SAME ORDER AS ENUM
    enum SOUNDS
    {
        SHOOT = 0,
        RELOAD = 1,
        EMPTY = 2
    }

    [Header("------AUDIO SOURCE------")]
    public AudioSource audioSource;

    [Header("------AUDIO CLIPS------")]
    public AudioClip[] Weapon_Sounds;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public void PlaySoundShoot()
    {
        audioSource.clip = Weapon_Sounds[(int)SOUNDS.SHOOT];
        audioSource.Play();
    }

    public void PlaySoundReload()
    {
        audioSource.clip = Weapon_Sounds[(int)SOUNDS.RELOAD];
        audioSource.Play();
    }
    public void PlaySoundEmpty()
    {
        audioSource.clip = Weapon_Sounds[(int)SOUNDS.EMPTY];
        audioSource.Play();
    }


}
