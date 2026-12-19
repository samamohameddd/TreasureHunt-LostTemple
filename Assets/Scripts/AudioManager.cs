using UnityEngine;

/// <summary>
/// Plays background music and sound effects. Created automatically (EnsureExists) and survives scene loads.
/// Audio clips are loaded from Assets/Resources/Audio. Missing clips are simply skipped (no errors).
/// </summary>
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    private AudioSource musicSource;
    private AudioSource sfxSource;

    public static void EnsureExists()
    {
        if (Instance == null) new GameObject("AudioManager").AddComponent<AudioManager>();
    }

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.loop = true;
        musicSource.volume = 0.35f;
        musicSource.playOnAwake = false;

        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.playOnAwake = false;

        AudioClip music = Resources.Load<AudioClip>("Audio/ambient_music");
        if (music != null)
        {
            musicSource.clip = music;
            musicSource.Play();
        }
    }

    public static void PlaySfx(string clipName, float volume = 1f)
    {
        if (Instance == null) return;
        AudioClip clip = Resources.Load<AudioClip>("Audio/" + clipName);
        if (clip != null) Instance.sfxSource.PlayOneShot(clip, volume);
    }
}
