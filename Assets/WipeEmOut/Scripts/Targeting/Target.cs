using UnityEngine;

/// <summary>
/// This component marks a game object as a potential Target for the targeting system.
/// It also allows for a default Target to be set, which can be used by other components that need a Target but don't have one specified.
/// </summary>
public class Target : MonoBehaviour
{
    /// <summary>
    /// The transform to default to.
    /// </summary>
    public static Target Default;

    [Tooltip("Whether this object should be the default target.")]
    public bool isDefaultTarget = false;

    void Awake()
    {
        if (isDefaultTarget)
        {
            //Set the default target to this object's transform
            Default = this;
        }
    }

    //OnDestroy runs when this component's game object is destroyed
    void OnDestroy()
    {
        //If we're the current default target...
        if (Default == this)
        {
            //Remove ourself from the default target (we don't exist anymore!)
            Default = null;
        }
    }
}
