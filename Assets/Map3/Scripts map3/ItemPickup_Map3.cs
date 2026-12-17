using UnityEngine;
using UnityEngine.InputSystem;

public class ItemPickup_Map3 : MonoBehaviour
{
    public enum ItemType { Gold, Health, ShootBuff, SkillBuff, Key1, Key2, Key3, Wood }

    [Header("Cấu Hình Chỉ Số Vật Phẩm")]
    public ItemType itemType;
    public int amount;

    [Header("Hình Ảnh Biểu Tượng Giao Diện Kết Thúc (MỚI)")]
    public Sprite itemIcon_Map3;

    [Header("Cấu Hình Khoảng Cách Nhặt (Nhấn phím F)")]
    public float pickupRadius = 1.5f;

    private bool isPlayerInRange = false;
    private PlayerControllerMap3 player;

    void Update()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            float distance = Vector2.Distance(transform.position, playerObj.transform.position);

            if (distance <= pickupRadius)
            {
                if (!isPlayerInRange)
                {
                    isPlayerInRange = true;
                    player = playerObj.GetComponent<PlayerControllerMap3>();

                    if (player != null)
                    {
                        player.ShowInteractionPrompt("[F] nhặt " + GetItemNameVisual());
                    }
                }

                if (Keyboard.current.fKey.wasPressedThisFrame && player != null)
                {
                    player.HideInteractionPrompt();

                    // Đẩy dữ liệu hình ảnh icon lên hòm đồ tĩnh của GameManager để in ra kết quả
                    if (GameManager_Map3.Instance != null)
                    {
                        GameManager_Map3.Instance.AddCollectedItemIcon_Map3(itemIcon_Map3);
                    }

                    // Nếu nhặt trang bị bổ trợ (Không phải gỗ) thì tăng bộ đếm vật phẩm khác
                    if (itemType != ItemType.Wood)
                    {
                        player.itemsCollectedCount_Map3++;
                    }

                    ApplyEffect(player);
                    Destroy(gameObject);
                }
            }
            else
            {
                if (isPlayerInRange)
                {
                    isPlayerInRange = false;
                    if (player != null) player.HideInteractionPrompt();
                    player = null;
                }
            }
        }
    }

    string GetItemNameVisual()
    {
        switch (itemType)
        {
            case ItemType.Gold: return "Vàng";
            case ItemType.Health: return "Bình Máu";
            case ItemType.ShootBuff: return "Sức mạnh Bắn";
            case ItemType.SkillBuff: return "Sức mạnh Kỹ năng";
            case ItemType.Key1: return "Chìa Khóa 1";
            case ItemType.Key2: return "Chìa Khóa 2";
            case ItemType.Key3: return "Chìa Khóa 3";
            case ItemType.Wood: return " Củi";
            default: return "Vật phẩm";
        }
    }

    void ApplyEffect(PlayerControllerMap3 player)
    {
        switch (itemType)
        {
            case ItemType.Gold:
                player.AddGold(amount);
                Debug.Log(" Đã nhặt " + amount + " Vàng!");
                break;

            case ItemType.Health:
                player.ChangeHealth(amount);
                Debug.Log(" Đã hồi " + amount + " Máu!");
                break;

            case ItemType.ShootBuff:
                player.shootDamage += amount;
                Debug.Log(" Sát thương Shoot tăng thêm: " + amount + "! Hiện tại: " + player.shootDamage);
                break;

            case ItemType.SkillBuff:
                player.skillDamage += amount;
                Debug.Log(" Sát thương Skill tăng thêm: " + amount + "! Hiện tại: " + player.skillDamage);
                break;

            case ItemType.Key1:
                player.hasKey1 = true;
                Debug.Log(" Đã nhặt Chìa khóa số 1!");
                break;

            case ItemType.Key2:
                player.hasKey2 = true;
                Debug.Log(" Đã nhặt Chìa khóa số 2!");
                break;

            case ItemType.Key3:
                player.hasKey3 = true;
                Debug.Log(" Đã nhặt Chìa khóa số 3!");
                break;

            case ItemType.Wood:
                player.AddWood_Map3(amount);
                Debug.Log(" Đã nhặt " + amount + " Khúc củi!");
                break;
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, pickupRadius);
    }
}