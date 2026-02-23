using UnityEngine;

public class PlayAudioWithoutRestart : MonoBehaviour
{
    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    /// <summary>
    /// Plays the audio clip if it is not already playing. If the audio source is currently playing, it will not restart the clip.
    /// </summary>
    public void Play()
    {
        if (audioSource.isPlaying)
        {
            return;
        }
        audioSource.Play();
    }
}
