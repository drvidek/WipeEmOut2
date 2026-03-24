using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using TMPro;

public class AutoButtonMenu : Menu
{
    [System.Serializable]
    public class AutoButton
    {
        public string label;
        public UnityEvent onClick;
    }

    public Button prefab;

    public RectTransform buttonContainer;

    public AutoButton[] buttons;

    public override void Open()
    {
        base.Open();
        PopulateButtons();
    }

    public void PopulateButtons()
    {
        if (buttonContainer.childCount > 0)
        {
            return;
        }

        foreach (AutoButton autoButton in buttons)
        {
            Button newButton = Instantiate(prefab, buttonContainer);
            newButton.onClick.AddListener(autoButton.onClick.Invoke);
            newButton.GetComponentInChildren<TextMeshProUGUI>().text = autoButton.label;
        }
    }
}
