using System.Linq;
using UnityEngine;
using TMPro;

public class QualityDropdown : MonoBehaviour
{
    private TMP_Dropdown dropdown;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        dropdown = GetComponent<TMP_Dropdown>();

        // Clear any existing options and add all the quality settings
        dropdown.ClearOptions();
        dropdown.AddOptions(QualitySettings.names.ToList());

        // If there's a Quality setitng saved,
        if (SavedSettings.HasKey("Quality"))
        {
            // Apply it
            dropdown.SetValueWithoutNotify(SavedSettings.LoadInt("Quality"));
        }
        else
        {
            // Else, use the current setting.
            dropdown.SetValueWithoutNotify(QualitySettings.GetQualityLevel());
        }
    }

    public void SetQualityLevel(int level)
    {
        QualitySettings.SetQualityLevel(level);
        SavedSettings.SaveInt("Quality", level);
    }
}
