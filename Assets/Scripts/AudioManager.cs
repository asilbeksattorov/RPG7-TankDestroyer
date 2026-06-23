using UnityEngine;

/// <summary>
/// Barcha audio bir joyda boshqariladi.
/// BackgroundMusic obyektiga yoki GameManager ga ulaymiz.
/// </summary>
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Fon musiqasi")]
    public AudioClip backgroundMusic;
    [Range(0f, 1f)] public float musicVolume = 0.4f;

    [Header("O'yin ovozlari")]
    public AudioClip shootSound;       // Raketa otilganda
    public AudioClip reloadSound;      // Qayta o'qlanganda
    public AudioClip tankExplosion;    // Tank portlaganda
    public AudioClip winSound;         // Level complete
    public AudioClip gameOverSound;    // Game over
    public AudioClip missionComplete;  // Barcha levellar tugaganda

    [Range(0f, 1f)] public float sfxVolume = 0.8f;

    private AudioSource _musicSource;
    private AudioSource _sfxSource;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        // Fon musiqasi uchun AudioSource
        _musicSource = gameObject.AddComponent<AudioSource>();
        _musicSource.loop = true;
        _musicSource.playOnAwake = false;
        _musicSource.volume = musicVolume;

        // Ovoz effektlari uchun AudioSource
        _sfxSource = gameObject.AddComponent<AudioSource>();
        _sfxSource.loop = false;
        _sfxSource.playOnAwake = false;
        _sfxSource.volume = sfxVolume;
    }

    void Start()
    {
        PlayMusic();
    }

    // ─── Musiqa ─────────────────────────────────────────────────

    public void PlayMusic()
    {
        if (backgroundMusic == null) return;
        _musicSource.clip = backgroundMusic;
        _musicSource.volume = musicVolume;
        _musicSource.Play();
    }

    public void StopMusic()
    {
        _musicSource.Stop();
    }

    public void SetMusicVolume(float vol)
    {
        musicVolume = Mathf.Clamp01(vol);
        _musicSource.volume = musicVolume;
    }

    // ─── Ovoz effektlari ─────────────────────────────────────────

    public void PlayShoot()    => PlaySFX(shootSound);
    public void PlayReload()   => PlaySFX(reloadSound);
    public void PlayExplosion()=> PlaySFX(tankExplosion);
    public void PlayWin()      { StopMusic(); PlaySFX(winSound); }
    public void PlayGameOver() { StopMusic(); PlaySFX(gameOverSound); }
    public void PlayMissionComplete() { StopMusic(); PlaySFX(missionComplete); }

    void PlaySFX(AudioClip clip)
    {
        if (clip == null) return;
        _sfxSource.volume = sfxVolume;
        _sfxSource.PlayOneShot(clip);
    }
}
