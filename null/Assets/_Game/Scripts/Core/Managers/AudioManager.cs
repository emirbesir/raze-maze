using System;
using UnityEngine;

public class AudioManager : SingletonMonoBehaviour<AudioManager>
{
    [Header("Audio Sources")]
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioSource musicSource;

    private float musicVolume = 1f;
    private float sfxVolume = 1f;

    public float MusicVolume => musicVolume;
    public float SFXVolume => sfxVolume;

    protected override void Awake()
    {
        base.Awake();

        if (sfxSource == null)
        {
            sfxSource = gameObject.AddComponent<AudioSource>();
        }
        if (musicSource == null)
        {
            musicSource = gameObject.AddComponent<AudioSource>();
        }
        
        musicSource.loop = true;
    }

    // private void Start()
    // {
    //     LoadAudioSettings();
    // }

    public void PlaySFX(AudioClip clip, float volumeMultiplier = 1f)
    {
        if (clip != null)
        {
            sfxSource.PlayOneShot(clip, sfxVolume * volumeMultiplier);
        }
    }

    public void PlayLoopingSFX(AudioClip clip, Transform parentTransform, float volumeMultiplier = 1f)
    {
        if (clip != null)
        {
            if (parentTransform.gameObject.TryGetComponent<AudioSource>(out AudioSource existingSource))
            {
                if (existingSource.clip == clip && existingSource.isPlaying)
                {
                    return; // Already playing this clip
                }
                else
                {
                    Destroy(existingSource); // Remove old source
                }
            }

            AudioSource loopingSource = parentTransform.gameObject.AddComponent<AudioSource>();
            loopingSource.clip = clip;
            loopingSource.volume = sfxVolume * volumeMultiplier;
            loopingSource.loop = true;
            loopingSource.Play();
        }
    }

    public void PlayMusic(AudioClip clip, float volumeMultiplier = 1f)
    {
        if (clip != null && musicSource.clip != clip)
        {
            musicSource.clip = clip;
            musicSource.volume = musicVolume * volumeMultiplier;
            musicSource.Play();
        }
    }

    public void StopMusic()
    {
        musicSource.Stop();
    }

    public void SetMusicVolume(float volume)
    {
        musicVolume = Mathf.Clamp01(volume);
        musicSource.volume = musicVolume;
        //SaveAudioSettings();
    }

    public void SetSFXVolume(float volume)
    {
        sfxVolume = Mathf.Clamp01(volume);
        //SaveAudioSettings();
    }

    public void StopLoopingSFX(AudioClip walkSound, Transform transform)
    {
        if (transform.gameObject.TryGetComponent<AudioSource>(out AudioSource existingSource))
        {
            if (existingSource.clip == walkSound)
            {
                existingSource.Stop();
                Destroy(existingSource);
            }
        }
    }

    // private void SaveAudioSettings()
    // {
    //     SaveData data = SaveManager.Instance.Load();
    //     data.musicVolume = musicVolume;
    //     data.sfxVolume = sfxVolume;
    //     SaveManager.Instance.Save(data);
    // }

    // private void LoadAudioSettings()
    // {
    //     SaveData data = SaveManager.Instance.Load();
    //     musicVolume = Mathf.Clamp01(data.musicVolume);
    //     sfxVolume = Mathf.Clamp01(data.sfxVolume);

    //     musicSource.volume = musicVolume;
    // }

    // private void ResetAudioSettings()
    // {
    //     musicVolume = 1f;
    //     sfxVolume = 1f;
    //     musicSource.volume = musicVolume;
    //     SaveAudioSettings();
    // }
}