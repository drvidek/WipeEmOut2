using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// Represents a menu in the game, which can be opened and closed. 
/// </summary>
public class Menu : MonoBehaviour
{
    // static means this variable is shared between all instances of the Menu class.
    // Here, it allows us to keep one central list of all menu instances in the scene.
    private static List<Menu> allMenus = new List<Menu>();

    [Tooltip("This event is triggered when the menu is opened.")]
    public UnityEvent onMenuOpened;

    [Tooltip("This event is triggered when the menu is closed.")]
    public UnityEvent onMenuClosed;

    void Start()
    {
        // Add this menu instance to the list of all menus when it is created.
        allMenus.Add(this);
    }

    void OnDestroy()
    {
        // Remove this menu instance from the list of all menus when it is destroyed.
        allMenus.Remove(this);
    }

    /// <summary>
    /// Opens the menu by setting the GameObject active. This will make the menu visible and interactive in the game.
    /// </summary>
    public virtual void Open()
    {
        gameObject.SetActive(true);
        onMenuOpened.Invoke();
    }

    /// <summary>
    /// Closes all other menus and opens this menu. This ensures that only one menu is open at a time.
    /// </summary>
    public void OpenExclusive()
    {
        CloseAll();
        Open();
    }

    /// <summary>
    /// Closes the menu by setting the GameObject inactive. This will hide the menu and make it non-interactive in the game.
    /// </summary>
    public virtual void Close()
    {
        gameObject.SetActive(false);
        onMenuClosed.Invoke();
    }

    /// <summary>
    /// Close all menus in the scene by turning off their GameObjects. 
    /// </summary>
    public static void CloseAll()
    {
        foreach (Menu menu in allMenus)
        {
            menu.Close();
        }
    }

}
