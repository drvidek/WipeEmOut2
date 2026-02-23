using UnityEngine;

/// <summary>
/// This component is used to mark objects that should persist across scene loads.
/// </summary>
public class PersistentObject : MonoBehaviour
{
    void Awake()
    {
        // Mark this object to not be destroyed when loading a new scene, so it can persist across scene loads.
        DontDestroyOnLoad(gameObject);
    }
}
