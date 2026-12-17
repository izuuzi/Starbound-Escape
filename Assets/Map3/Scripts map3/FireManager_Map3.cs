using UnityEngine;
using UnityEngine.UI;

public class FireManager_Map3 : MonoBehaviour
{
    public float currentFireTime = 0f;
    public float maxFireTime = 30f;
    public Slider fireSlider;
    public GameObject fireEffect;

    void Update()
    {
        if (currentFireTime > 0)
        {
            currentFireTime -= Time.deltaTime;
            if (!fireEffect.activeSelf) fireEffect.SetActive(true);
        }
        else
        {
            currentFireTime = 0;
            if (fireEffect.activeSelf) fireEffect.SetActive(false);
        }

        if (fireSlider != null) fireSlider.value = currentFireTime / maxFireTime;
    }

    public void AddFuel_Map3(float amount)
    {
        currentFireTime = Mathf.Min(currentFireTime + amount, maxFireTime);
    }
}