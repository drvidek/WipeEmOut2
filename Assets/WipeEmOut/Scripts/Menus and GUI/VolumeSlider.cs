using UnityEngine;
using UnityEngine.UI;

public class VolumeSlider : MonoBehaviour
{
    public string channelName;

    private AudioManager audioManager;

    private Slider slider;

    void Start()
    {
        slider.SetValueWithoutNotify(SavedSettings.LoadFloat(channelName));
    }

    public void SetVolume(float volume)
    {
        audioManager.SetVolume(channelName, volume);
    }
}
