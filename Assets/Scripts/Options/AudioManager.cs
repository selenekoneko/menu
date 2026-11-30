using UnityEditorInternal;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager audioManagerInstance;
    private void Awake()
    {
        if (audioManagerInstance == null)
        {
            audioManagerInstance = this;
        }
        else if (audioManagerInstance != null && audioManagerInstance != this)
        {
            Destroy(this.gameObject);
        }
        DontDestroyOnLoad(this.gameObject);
    }

    [SerializeField] AudioSource _musicSource;
    [SerializeField] AudioSource _sfxSource;
    [SerializeField] AudioClip _music;

    public void PlayMusic(AudioClip music)
    {
        if (_musicSource != null && _music != null)
        {
            _musicSource.clip = _music;
            _musicSource.loop = true;
            _musicSource.Play();
        }
    }
    public void PlaySFX(AudioClip sound)
    {
        if (_sfxSource != null && sound != null)
        {
            _sfxSource.PlayOneShot(sound);
        }
    }

    private void Start()
    {
        PlayMusic(_music);
    }
}
