using UnityEngine;

public class Manager_Audio : MonoBehaviour
{
    public static Manager_Audio Instance;

    [Header("------AUDIO SOURCE------")]
    public AudioSource _MusicAudioSource;
    public AudioSource _SFSXAudioSource;

    [Header("------BACKGROUND MUSIC------")]
    public AudioClip BackgroundMusic;

    [Header("------SFX------")]
    public AudioClip[] LIST_SFX;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        _MusicAudioSource.clip = BackgroundMusic;
        _MusicAudioSource.Play();
    }



}
