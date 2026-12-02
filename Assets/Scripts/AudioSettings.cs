using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class AudioSettings : MonoBehaviour
{
    [SerializeField] AudioMixer mixer;

    [Header("Sliders")]
    [SerializeField] Slider masterSlider;
    [SerializeField] Slider musicSlider;
    [SerializeField] Slider sfxSlider;

    string MasterParam = "MasterVolume";
    string MusicParam = "MusicVolume";
    string SfxParam = "SfxVolume";

    void Start()
    {
        // Loads saved values (1 = max volume by default)
        masterSlider.value = PlayerPrefs.GetFloat(MasterParam, 1f);
        musicSlider.value = PlayerPrefs.GetFloat(MusicParam, 1f);
        sfxSlider.value = PlayerPrefs.GetFloat(SfxParam, 1f);

        // Applies them to the mixer
        SetVolume(MasterParam, masterSlider.value);
        SetVolume(MusicParam, musicSlider.value);
        SetVolume(SfxParam, sfxSlider.value);

        // Each slider calls its own method when moved
        masterSlider.onValueChanged.AddListener(v => SetVolume(MasterParam, v));
        musicSlider.onValueChanged.AddListener(v => SetVolume(MusicParam, v));
        sfxSlider.onValueChanged.AddListener(v => SetVolume(SfxParam, v));
    }

    void SetVolume(string parameter, float sliderValue)
    {
        // The mixer works in decibels (-80 to 0), the slider in 0.0001 to 1
        mixer.SetFloat(parameter, Mathf.Log10(sliderValue) * 20f);

        PlayerPrefs.SetFloat(parameter, sliderValue);
    }
}