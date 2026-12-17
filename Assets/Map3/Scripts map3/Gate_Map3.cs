using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class Gate_Map3 : MonoBehaviour
{
    [Header("Cấu Hình Định Danh Cổng")]
    public int gateID = 1;

    [Header("Cấu Hình Khoảng Cách")]
    public float openRadius = 2.2f;

    private bool isPlayerInRange = false;
    private PlayerControllerMap3 player;

    void Update()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            float distance = Vector2.Distance(transform.position, playerObj.transform.position);

            if (distance <= openRadius)
            {
                if (!isPlayerInRange)
                {
                    isPlayerInRange = true;
                    player = playerObj.GetComponent<PlayerControllerMap3>();

                    if (player != null)
                    {
                        player.ShowInteractionPrompt("Nhấn F để mở cửa số " + gateID);
                    }
                }

                if (Keyboard.current.fKey.wasPressedThisFrame && player != null)
                {
                    bool hasRightKey = false;
                    if (gateID == 1 && player.hasKey1) hasRightKey = true;
                    else if (gateID == 2 && player.hasKey2) hasRightKey = true;
                    else if (gateID == 3 && player.hasKey3) hasRightKey = true;

                    if (hasRightKey)
                    {
                        OpenGate();
                    }
                    else
                    {
                        // GỌI HÀM THÔNG BÁO TẬP TRUNG QUA PLAYER (FIX LỖI BIẾN MẤT CHỮ NHANH)
                        player.ShowGlobalNotification("Không có chìa khóa " + gateID + ", tìm xung quanh", 2f);
                    }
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

    void OpenGate()
    {
        Debug.Log("🚪 Cổng số " + gateID + " đã được mở rộng!");
        if (player != null) player.HideInteractionPrompt();
        Destroy(gameObject);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, openRadius);
    }
}