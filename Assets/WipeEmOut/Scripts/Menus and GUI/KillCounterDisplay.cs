using UnityEngine;
using TMPro;

public class KillCounterDisplay : MonoBehaviour
{
    private TextMeshProUGUI display;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        display = GetComponent<TextMeshProUGUI>();
        SetDisplay(0);
    }

    /// <summary>
    /// Set the display to say 'Kills: x' where x is the input amount, e.g. 'Kills: 10'
    /// </summary>
    /// <param name="amount"></param>
    public void SetDisplay(int amount)
    {
        display.text = $"Kills: {amount}";
    }
}
