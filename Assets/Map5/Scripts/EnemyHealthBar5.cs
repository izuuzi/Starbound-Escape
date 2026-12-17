using UnityEngine;
using UnityEngine.UI;

public class EnemyHealthBar5 : MonoBehaviour
{
    public Slider healthSlider;

    // Hàm này giúp set giá trị ban đầu khi quái vừa xuất hiện
    public void Setup(int maxHealth)
    {
        if (healthSlider != null)
        {
            healthSlider.maxValue = maxHealth;
            healthSlider.value = maxHealth;
        }
    }

    public void UpdateHealthBar(int currentHealth)
    {
        if (healthSlider != null)
        {
            healthSlider.value = currentHealth;
        }
    }
}