using UnityEngine;

public class CountMyKill : MonoBehaviour
{
    // When this component is destroyed, add one kill to the counter.
    public void AddKill()
    {
        FindAnyObjectByType<KillCounter>().AddKill();
    }
}
