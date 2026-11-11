using System;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;
    [SerializeField]
    private Sound[] musicSounds, sfxSounds;
    [SerializeField]
    private AudioSource musicSource, sfxSource;

    // Keep audio manager instance
    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    // Play "Theme" Music at Start
    private void Start()
    {
        PlayMusic("Theme");
    }

    // Find music name and Play
    public void PlayMusic(string name)
    {
        Sound musicSound = Array.Find(musicSounds, s => s.name.Equals(name));
        if (musicSound != null)
        {
            musicSource.clip = musicSound.clip;
            musicSource.Play();
        }
    }

    // Find sfx name and Play one time
    public void PlaySFX(string name)
    {
        Sound sfxSound = Array.Find(sfxSounds, s => s.name.Equals(name));
        if (sfxSound != null)
        {
            sfxSource.PlayOneShot(sfxSound.clip);
        }
    }

    // Toggle music
    public void ToggleMusic() => musicSource.mute = !musicSource.mute;

    // Toggle SFX
    public void ToggleSFX() => sfxSource.mute = !sfxSource.mute;

    // Set Volume by Slider
    public void MusicVolume(float volume) => musicSource.volume = volume;

    // Set Volume by Slider
    public void SFXVolume(float volume) => sfxSource.volume = volume;

    // Get Music Volume
    public float GetMusicVolume () => musicSource.volume;

    // Get SFX Volume
    public float GetSFXVolume () => sfxSource.volume;

    // Get Music Is Mute
    public bool IsMusicMute() => musicSource.mute;

    // Get SFX is Mute
    public bool IsSFXMute() => sfxSource.mute == true;
}
