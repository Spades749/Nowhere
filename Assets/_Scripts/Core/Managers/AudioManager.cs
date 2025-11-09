using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Audio Mixer")]
    [SerializeField] private AudioMixer audioMixer;

    [Header("Audio Sources")]
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource hitmarkerSource;

    [Header("SFX Clips")]
    [SerializeField] private AudioClip hitmarkerSound;
    [SerializeField] private AudioClip headshotSound;
    [SerializeField] private AudioClip killSound;

    private const string MASTER_VOLUME = "MasterVolume";
    private const string SFX_VOLUME = "SFXVolume";
    private const string MUSIC_VOLUME = "MusicVolume";
    private const string HITMARKER_VOLUME = "HitmarkerVolume";

    private void Awake()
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

        InitializeAudioSources();
    }

    private void Start()
    {
        LoadAudioSettings();
    }

    private void InitializeAudioSources()
    {
        if (sfxSource == null)
        {
            GameObject sfxObj = new GameObject("SFXSource");
            sfxObj.transform.SetParent(transform);
            sfxSource = sfxObj.AddComponent<AudioSource>();
            sfxSource.playOnAwake = false;
            sfxSource.spatialBlend = 0f;
        }

        if (musicSource == null)
        {
            GameObject musicObj = new GameObject("MusicSource");
            musicObj.transform.SetParent(transform);
            musicSource = musicObj.AddComponent<AudioSource>();
            musicSource.playOnAwake = false;
            musicSource.loop = true;
            musicSource.spatialBlend = 0f;
        }

        if (hitmarkerSource == null)
        {
            GameObject hitmarkerObj = new GameObject("HitmarkerSource");
            hitmarkerObj.transform.SetParent(transform);
            hitmarkerSource = hitmarkerObj.AddComponent<AudioSource>();
            hitmarkerSource.playOnAwake = false;
            hitmarkerSource.spatialBlend = 0f;
        }

        if (audioMixer != null)
        {
            AudioMixerGroup[] groups = audioMixer.FindMatchingGroups("Master");
            if (groups.Length > 0)
            {
                AudioMixerGroup sfxGroup = System.Array.Find(audioMixer.FindMatchingGroups("SFX"), g => g.name == "SFX");
                AudioMixerGroup musicGroup = System.Array.Find(audioMixer.FindMatchingGroups("Music"), g => g.name == "Music");
                AudioMixerGroup hitmarkerGroup = System.Array.Find(audioMixer.FindMatchingGroups("Hitmarker"), g => g.name == "Hitmarker");

                if (sfxGroup != null) sfxSource.outputAudioMixerGroup = sfxGroup;
                if (musicGroup != null) musicSource.outputAudioMixerGroup = musicGroup;
                if (hitmarkerGroup != null) hitmarkerSource.outputAudioMixerGroup = hitmarkerGroup;
            }
        }
    }

    private void LoadAudioSettings()
    {
        if (PlayerPreferences.Instance != null)
        {
            SetMasterVolume(PlayerPreferences.Instance.Data.masterVolume);
            SetSFXVolume(PlayerPreferences.Instance.Data.sfxVolume);
            SetMusicVolume(PlayerPreferences.Instance.Data.musicVolume);
            SetHitmarkerVolume(PlayerPreferences.Instance.Data.hitmarkerVolume);
        }
    }

    #region Volume Control

    public void SetMasterVolume(float volume)
    {
        if (audioMixer != null)
        {
            float dB = VolumeToDecibel(volume);
            audioMixer.SetFloat(MASTER_VOLUME, dB);
        }
    }

    public void SetSFXVolume(float volume)
    {
        if (audioMixer != null)
        {
            float dB = VolumeToDecibel(volume);
            audioMixer.SetFloat(SFX_VOLUME, dB);
        }
    }

    public void SetMusicVolume(float volume)
    {
        if (audioMixer != null)
        {
            float dB = VolumeToDecibel(volume);
            audioMixer.SetFloat(MUSIC_VOLUME, dB);
        }
    }

    public void SetHitmarkerVolume(float volume)
    {
        if (audioMixer != null)
        {
            float dB = VolumeToDecibel(volume);
            audioMixer.SetFloat(HITMARKER_VOLUME, dB);
        }
    }

    private float VolumeToDecibel(float volume)
    {
        if (volume <= 0f)
            return -80f;
        return Mathf.Log10(volume) * 20f;
    }

    #endregion

    #region Play Audio

    public void PlaySFX(AudioClip clip, float volumeMultiplier = 1f)
    {
        if (clip != null && sfxSource != null)
        {
            sfxSource.PlayOneShot(clip, volumeMultiplier);
        }
    }

    public void PlayHitmarker()
    {
        if (hitmarkerSound != null && hitmarkerSource != null)
        {
            hitmarkerSource.PlayOneShot(hitmarkerSound);
        }
    }

    public void PlayHeadshot()
    {
        if (headshotSound != null && hitmarkerSource != null)
        {
            hitmarkerSource.PlayOneShot(headshotSound);
        }
    }

    public void PlayKill()
    {
        if (killSound != null && sfxSource != null)
        {
            sfxSource.PlayOneShot(killSound);
        }
    }

    public void PlayMusic(AudioClip musicClip)
    {
        if (musicClip != null && musicSource != null)
        {
            musicSource.clip = musicClip;
            musicSource.Play();
        }
    }

    public void StopMusic()
    {
        if (musicSource != null)
        {
            musicSource.Stop();
        }
    }

    public void PauseMusic()
    {
        if (musicSource != null)
        {
            musicSource.Pause();
        }
    }

    public void ResumeMusic()
    {
        if (musicSource != null)
        {
            musicSource.UnPause();
        }
    }

    #endregion
}