using UnityEngine;
using UnityEngine.Events;

public class FullscreenManager : MonoBehaviour
{
    public UnityEvent<bool> onFullscreenToggled;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        // If there is a saved fullscreen setting
        if (SavedSettings.HasKey("Fullscreen"))
        {
            // Load the saved fullscreen setting, apply it, and push it to any listeners
            bool isFullscreen = SavedSettings.LoadInt("Fullscreen") == 1;
            SetFullscreen(isFullscreen);
        }
    }

    public void SetFullscreen(bool isFullscreen)
    {
        // Set the fullscreen mode, save the setting, and push it to any listeners
        Screen.fullScreen = isFullscreen;
        SavedSettings.SaveInt("Fullscreen", isFullscreen ? 1 : 0);
        onFullscreenToggled.Invoke(isFullscreen);
    }
}
