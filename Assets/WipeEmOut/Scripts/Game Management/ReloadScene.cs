using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// This component allows the current scene to be reloaded when the Reload method is called. 
/// </summary>
public class ReloadScene : MonoBehaviour
{
    /// <summary>
    /// Gets the current scene's build index, and uses it to reload the scene.
    /// </summary>
    public void Reload()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
