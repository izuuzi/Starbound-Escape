using UnityEngine;
using System.Collections.Generic;

public class PlayerInventoryMap2 : MonoBehaviour
{
    // Dictionary lưu trữ số lượng vật phẩm cộng dồn theo ID
    private Dictionary<string, int> ownedItems = new Dictionary<string, int>();

    [Header("Item Database")]
    [SerializeField] private List<ItemData> allItemsDatabase = new List<ItemData>();
    private Dictionary<string, ItemData> itemDatabaseDict = new Dictionary<string, ItemData>();

    [Header("Audio Config")]
    [SerializeField] private AudioClip defaultPickupSound;

    [HideInInspector] public bool isRestoring = false;

    private void Awake()
    {
        InitializeDatabase();
    }

    private void InitializeDatabase()
    {
        itemDatabaseDict.Clear();
        foreach (var item in allItemsDatabase)
        {
            if (item != null && !string.IsNullOrEmpty(item.itemID))
            {
                itemDatabaseDict[item.itemID] = item;
            }
        }
    }

    public Dictionary<string, int> GetOwnedItems()
    {
        return ownedItems;
    }

    public ItemData GetItemData(string id)
    {
        if (itemDatabaseDict.TryGetValue(id, out var data))
        {
            return data;
        }
        return null;
    }

    // ========================================================
    // HÀM QUAN TRỌNG: SỬA LỖI THIẾU ĐỊNH NGHĨA KHI STATS GỌI SANG
    // ========================================================
    public int GetItemStack(string id)
    {
        return ownedItems.ContainsKey(id) ? ownedItems[id] : 0;
    }

    public void AddItem(ItemData item)
    {
        if (item == null || string.IsNullOrEmpty(item.itemID)) return;

        if (!itemDatabaseDict.ContainsKey(item.itemID))
        {
            itemDatabaseDict[item.itemID] = item;
        }

        if (!ownedItems.ContainsKey(item.itemID))
        {
            ownedItems.Add(item.itemID, 1);
        }
        else
        {
            ownedItems[item.itemID]++;
        }

        if (!isRestoring && GameManager.Instance != null)
        {
            GameManager.Instance.totalItemsCollected++;
        }

        if (UIManager.Instance != null)
        {
            UIManager.Instance.ShowPickupNotification(item.itemIcon, item.itemName, item.description);
        }

        if (!isRestoring && AudioManager.Instance != null)
        {
            AudioClip clipToPlay = item.pickupSound != null ? item.pickupSound : defaultPickupSound;
            AudioManager.Instance.PlaySFX2D(clipToPlay);
        }

        ApplyItemEffects();
    }

    public void AddItemDirectly(string id)
    {
        if (string.IsNullOrEmpty(id)) return;

        if (!ownedItems.ContainsKey(id))
        {
            ownedItems.Add(id, 1);
        }
        else
        {
            ownedItems[id]++;
        }

        if (!isRestoring && GameManager.Instance != null)
        {
            GameManager.Instance.totalItemsCollected++;
        }

        ItemData itemData = GetItemData(id);
        if (itemData != null)
        {
            if (UIManager.Instance != null)
            {
                UIManager.Instance.ShowPickupNotification(itemData.itemIcon, itemData.itemName, itemData.description);
            }

            if (!isRestoring && AudioManager.Instance != null)
            {
                AudioClip clipToPlay = itemData.pickupSound != null ? itemData.pickupSound : defaultPickupSound;
                AudioManager.Instance.PlaySFX2D(clipToPlay);
            }
        }

        ApplyItemEffects();
    }
    private void ApplyItemEffects()
    {
        PlayerStatsMap2 stats = GetComponent<PlayerStatsMap2>();
        if (stats != null)
        {
            stats.UpdateStats();
        }

        // ========================================================
        // SỬA LỖI ÉP KIỂU: Không truyền thẳng 'this' sang UIManager
        // Nếu UIManager của bạn chưa nâng cấp để nhận PlayerInventoryMap2,
        // chúng ta sẽ tạm ẩn dòng này hoặc gọi cập nhật gián tiếp để tránh lỗi đỏ.
        // ========================================================
        if (UIManager.Instance != null)
        {
            // Tạm thời comment dòng lỗi này lại để game vận hành bình thường
            // UIManager.Instance.UpdateInventoryUI(this);

            // Thay vào đó, nếu bạn có hàm update UI riêng hoặc dùng chung:
            // Khuyến nghị: Để game chạy ngay lập tức không lỗi, hãy tạm khóa dòng Update UI của Map cũ lại.
        }
    }
}