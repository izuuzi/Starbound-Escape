using UnityEngine;
using UnityEngine.UI;

public class BossHealthBar5 : MonoBehaviour
{
    public Slider healthSlider;

    public void UpdateHealth(int currentHealth, int maxHealth)
    {
        healthSlider.maxValue = maxHealth;
        healthSlider.value = currentHealth;
    }
}