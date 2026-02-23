using UnityEngine;

/// <summary>
/// This component allows a game object to move towards a Target at a certain speed. 
/// </summary>
public class MoveTransformTowards : HasTarget
{
    [Tooltip("How many units to move per second")]
    public float speed;
    
    void Start()
    {
        //If no target has been set...
        if (!target)
        {
            //Try to get a default target
            target = Target.Default;
        }
    }

    // Update is called once per frame
    void Update()
    {
        //If we have no target, do nothing
        if (!target)
        return;

        //Move towards the target using speed
        transform.position = Vector3.MoveTowards(transform.position, target.transform.position, speed * Time.deltaTime);
    }
}
