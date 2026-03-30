using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    [Tooltip("The DamageReceiver component that this health bar will display the health of.")]
    public DamageReceiver damageReceiver;

    [Tooltip("The gradient of the healthbar as it changes in value.")]
    public Gradient gradient;

    //The Image component on this game object, which will be used to display the health bar's fill amount.
    private Image healthBarImage;

    void Start()
    {
        // Get the Image component on this game object
        healthBarImage = GetComponent<Image>();

        // Add a listener to the damage receiver's onTakeDamage event, so that the health bar will update whenever the damage receiver takes damage.
        damageReceiver.onTakeDamage.AddListener(SetFillAmount);

        // Set the health bar's fill amount to match the damage receiver's current health percentage at the start of the game.
        SetFillAmount();
    }

    /// <summary>
    /// Update the health bar's fill amount to match the damage receiver's current health percentage.
    /// </summary>
    void SetFillAmount()
    {
        healthBarImage.fillAmount = damageReceiver.GetHealthPercent();
        healthBarImage.color = gradient.Evaluate(healthBarImage.fillAmount);
    }
}
