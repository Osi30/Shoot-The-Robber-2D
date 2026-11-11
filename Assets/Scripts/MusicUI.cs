using UnityEngine;
using UnityEngine.UI;

public class MusicUI : MonoBehaviour
{
    [SerializeField]
    private Slider _musicSlider, _sfxSlider;

    // Setup volume for Slider
    private void Start()
    {
        SetVolume();
    }

    private void SetVolume()
    {
        _musicSlider.value = AudioManager.Instance.GetMusicVolume();
        _sfxSlider.value = AudioManager.Instance.GetSFXVolume();
    }

    // Toggle music
    public void ToggleMusic()
    {
        AudioManager.Instance.PlaySFX("ButtonPress");
        AudioManager.Instance.ToggleMusic();
        if (AudioManager.Instance.IsMusicMute()) _musicSlider.value = 0;
    }

    // Toggle SFX
    public void ToggleSFX()
    {
        AudioManager.Instance.PlaySFX("ButtonPress");
        AudioManager.Instance.ToggleSFX();
        if (AudioManager.Instance.IsSFXMute()) _sfxSlider.value = 0;
    }

    // Set Volume by Slider
    public void MusicVolume()
    {
        AudioManager.Instance.MusicVolume(_musicSlider.value);
        if (AudioManager.Instance.IsMusicMute()) ToggleMusic();
    }

    // Set Volume by Slider
    public void SFXVolume()
    {
        AudioManager.Instance.SFXVolume(_sfxSlider.value);
        if (AudioManager.Instance.IsSFXMute()) ToggleSFX();
    }
}
