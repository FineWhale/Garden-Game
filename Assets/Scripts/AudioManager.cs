using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    [Header("Background Music")]
    public AudioClip backgroundMusic;
    public float musicVolume = 0.3f;

    [Header("Ambient Sounds")]
    public AudioClip ambientSound;
    public float ambientVolume = 0.2f;

    private AudioSource musicSource;
    private AudioSource ambientSource;

    void Awake()
    {
        // Singleton pattern
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        // Create music source
        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.clip = backgroundMusic;
        musicSource.volume = musicVolume;
        musicSource.loop = true;
        musicSource.playOnAwake = true;
        musicSource.Play();

        // Create ambient source
        ambientSource = gameObject.AddComponent<AudioSource>();
        ambientSource.clip = ambientSound;
        ambientSource.volume = ambientVolume;
        ambientSource.loop = true;
        ambientSource.playOnAwake = true;
        ambientSource.Play();
    }

    public void PlaySFX(AudioClip clip, float volume = 1f)
    {
        if (clip != null)
        {
            AudioSource.PlayClipAtPoint(clip, Camera.main.transform.position, volume);
        }
    }
}
