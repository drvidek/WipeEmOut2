using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// This component ensures that persistent objects do not duplicate when reloading a scene.
/// Objects are identified by their id string, and only one instance of each id can exist at a time. 
/// If a new instance of an id is created while another instance with the same id already exists, the new instance will destroy itself.
/// </summary>
public class UniqueObject : MonoBehaviour
{
    // This static dictionary keeps track of all unique objects in the scene, using their id as the key.
    private static Dictionary<string, UniqueObject> uniqueObjects = new Dictionary<string, UniqueObject>();

    [Tooltip("The id of this unique object. Only one instance of each id can exist at a time.")]
    public string id;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        // If an object with this id already exists...
        if (uniqueObjects.ContainsKey(id))
        {
            // Destroy this new instance to prevent duplication.
            Destroy(gameObject);
        }
        else
        {
            // Otherwise, add this object to the dictionary of unique objects.
            uniqueObjects[id] = this;
        }
    }

    void OnDestroy()
    {
        // If this object is being destroyed and it is currently considered the unique instance...
        if (uniqueObjects.ContainsKey(id) && uniqueObjects[id] == this)
        {
            // Remove this object from the dictionary of unique objects, so a new instance can take its place if needed.
            uniqueObjects.Remove(id);
        }
    }
}
