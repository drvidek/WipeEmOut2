using UnityEngine;
using UnityEngine.UI;

public class FullscreenToggle : MonoBehaviour
{
    private Toggle toggle;
    private FullscreenManager fullscreenManager;

    void Start()
    {
        toggle = GetComponent<Toggle>();
        toggle.SetIsOnWithoutNotify(SavedSettings.LoadInt("Fullscreen") == 1);

        fullscreenManager = FindAnyObjectByType<FullscreenManager>();
    }

    public void SetFullscreen(bool value)
    {
        fullscreenManager.SetFullscreen(value);
    }
}
