using UnityEngine;

public class LoadQualitySetting : MonoBehaviour
{
    void Awake()
    {
        if (SavedSettings.HasKey("Quality"))
        {
            QualitySettings.SetQualityLevel(SavedSettings.LoadInt("Quality"));
        }
    }
}
