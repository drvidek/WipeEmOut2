using UnityEngine;

/// <summary>
/// This component allows a game object to destroy itself when the DestroySelf method is called.
/// This can be called by a UnityEvent or other script to allow for more flexible destruction of game objects.
/// </summary>
public class SelfDestruct : MonoBehaviour
{
    /// <summary>
    /// Destroy this game object.
    /// </summary>
    public void DestroySelf()
    {
        Destroy(gameObject);
    }

    /// <summary>
    /// Destroy this game object after a delay in seconds. 
    /// </summary>
    /// <param name="delay"></param>
    public void DestroySelf(float delay)
    {
        Destroy(gameObject, delay);
    }
}
