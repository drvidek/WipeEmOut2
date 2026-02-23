using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    [Tooltip("The audio mixer that controls the game's audio. This should be set to the AudioMixer asset in the project.")]
    public AudioMixer audioMixer;

    [Tooltip("The names of the audio mixer channels that can be controlled by this audio manager. These should match the exposed parameters in the audio mixer.")]
    public string[] channelNames = new string[] { "MasterVolume", "MusicVolume", "SFXVolume" };

    void Start()
    {
        foreach (string channelName in channelNames)
        {
            // If there is no saved volume level for this channel in player prefs...
            if (!SavedSettings.HasKey(channelName))
            {
                // Skip it and move on to the next channel.
                continue;
            }

            // Load the saved volume level for this channel 
            float savedVolume = SavedSettings.LoadFloat(channelName);
            
            // Set the volume of this channel to the saved volume level.
            SetVolume(channelName, savedVolume);
        }
    }

    /// <summary>
    /// Sets the volume of the specified audio mixer channel to the given volume level.
    /// </summary>
    /// <param name="channelName"></param>
    /// <param name="volume"></param>
    public void SetVolume(string channelName, float volume)
    {
        // Set the volume of the specified channel to the given volume level.
        audioMixer.SetFloat(channelName, volume);

        // Save the volume level to player prefs, so that it can be loaded later. 
        SavedSettings.SaveFloat(channelName, volume);
    }
}
