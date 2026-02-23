using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// This component allows the game to be paused and unpaused.
/// </summary>
public class Pauser : MonoBehaviour
{
    [Tooltip("This event is triggered when the pause state changes, and sends the new pause state as a bool parameter.")]
    public UnityEvent<bool> onPauseStateChanged;

    //Whether or not the game is currently paused
    private bool isPaused;

    /// <summary>
    /// Returns true if the game is paused, otherwise returns false.
    /// </summary>
    /// <returns></returns>
    public bool GetPausedState()
    {
        return isPaused;
    }

    /// <summary>
    /// Toggle whether the game is paused or not, setting the paused state and the pause screen.
    /// </summary>
    public void TogglePause()
    {
        isPaused = !isPaused;
        if (isPaused)
        {
            Time.timeScale = 0f;
        }
        else
        {
            Time.timeScale = 1f;
        }

        // Push the new pause state to any listeners
        onPauseStateChanged.Invoke(isPaused);
    }

    /// <summary>
    /// Directly set whether the game is paused or not.
    /// </summary>
    /// <param name="paused"></param>
    public void SetPause(bool paused)
    {
        // If the desired pause state is different from the current pause state,
        if (paused != isPaused)
        {
            // Toggle the pause state
            TogglePause();
        }
    }

    void OnDestroy()
    {
        /// Make sure the game is unpaused when this object is destroyed,
        /// otherwise the game will be stuck paused.
        SetPause(false);
    }
}
