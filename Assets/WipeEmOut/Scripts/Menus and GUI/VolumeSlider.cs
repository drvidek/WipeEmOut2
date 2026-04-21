using UnityEngine;
using UnityEngine.UI;

public class VolumeSlider : MonoBehaviour
{
    public string channelName;

    private AudioManager audioManager;

    private Slider slider;

    void Start()
    {
        audioManager = FindAnyObjectByType<AudioManager>();
        slider = GetComponentInChildren<Slider>();

        // This allows us to convert the actual volume into a slider value from 0-1
        float rawVolume = SavedSettings.LoadFloat(channelName);
        float sliderValue = Mathf.InverseLerp(-80, 10, rawVolume);
        slider.SetValueWithoutNotify(sliderValue);
    }

    public void SetVolume(float volume)
    {
        // By lerping here, we don't need to change our sliders min/max from 0-1 
        float volumeActual = Mathf.Lerp(-80, 10, volume);
        audioManager.SetVolume(channelName, volumeActual);
    }
}
