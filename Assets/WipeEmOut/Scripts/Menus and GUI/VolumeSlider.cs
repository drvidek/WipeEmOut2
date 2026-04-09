using UnityEngine;
using UnityEngine.UI;

public class VolumeSlider : MonoBehaviour
{
    public string channelName;

    private AudioManager audioManager;

    private Slider slider;

    void Start()
    {
        slider = GetComponentInChildren<Slider>();
        slider.SetValueWithoutNotify(SavedSettings.LoadFloat(channelName));
    }

    public void SetVolume(float volume)
    {
        // By lerping here, we don't need to change our sliders min/max from 0-1 
        float volumeActual = Mathf.Lerp(-80, 10, volume);
        audioManager.SetVolume(channelName, volumeActual);
    }
}
