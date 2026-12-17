using UnityEngine;
using TMPro; // Nếu dùng TextMeshPro

public class InventoryManager5 : MonoBehaviour
{
    public static InventoryManager5 instance; // Tạo singleton để gọi từ bất kỳ đâu
    public int itemAmount = 0;
    public TextMeshProUGUI itemText; // Kéo thả UI Text vào đây

    void Awake()
    {
        instance = this;
    }

    public void AddItem(int amount)
    {
        itemAmount += amount;
        UpdateUI();
    }

    void UpdateUI()
    {
        if (itemText != null)
            itemText.text = " Đường   X  " + itemAmount.ToString();
    }
}