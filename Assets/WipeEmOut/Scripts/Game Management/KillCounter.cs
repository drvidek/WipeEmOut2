using UnityEngine;
using UnityEngine.Events;

public class KillCounter : MonoBehaviour
{
    // The current number of kills this round.
    private int currentCount;

    [Tooltip("Invoked when a kill is added. The new total count is passed as a parameter.")]
    public UnityEvent<int> onCountChange;

    /// <summary>
    /// Add one kill to the counter and notify listeners of the change.
    /// </summary>
    public void AddKill()
    {
        currentCount++;
        onCountChange.Invoke(currentCount);
    }

}
