using UnityEngine;

/// <summary>
/// This abstract component represents something that has a Target.
/// It is used as a base class for components that need to reference a Target.
/// </summary>
public abstract class HasTarget : MonoBehaviour
{
    [Tooltip("What Target component to target")]
    public Target target;
}
