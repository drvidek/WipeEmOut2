using UnityEngine;

/// <summary>
/// This component allows a transform to be "ejected" from its parent, either one level up the hierarchy or completely to the root of the scene.
/// This is useful for things like projectiles, which may be spawned as children of a weapon but should not be destroyed when the weapon is destroyed.
/// </summary>
public class Ejectable : MonoBehaviour
{
    /// <summary>
    /// Whether to eject a single parent up the hierarchy, or unparent completely to the root of the scene
    /// </summary>
    public enum Mode
    {
        Partial,
        Total
    }

    /// <summary>
    /// Eject this transform using the given mode.
    /// </summary>
    /// <param name="mode"></param>
    public void Eject(Mode mode)
    {
        if (mode == Mode.Partial)
            EjectPartial();
        else
            EjectTotal();
    }

    /// <summary>
    /// Eject this transform one parent upwards in the hierarchy.
    /// </summary>
    public void EjectPartial()
    {
        transform.parent = transform.parent.parent ? transform.parent.parent : null;
    }

    /// <summary>
    /// Eject this transform into the root of the scene.
    /// </summary>
    public void EjectTotal()
    {
        transform.parent = null;
    }
}
