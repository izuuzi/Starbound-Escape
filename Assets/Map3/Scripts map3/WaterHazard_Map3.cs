using UnityEngine;
using TMPro; // Thêm thư viện để quản lý UI TextMeshPro

public class WaterHazard_Map3 : MonoBehaviour
{
    [Header("Cấu hình Sát thương")]
    public int damagePerTick = 5;       // Sát thương mỗi nhịp trừ
    public float tickInterval = 0.5f;   // Thời gian giữa các nhịp trừ (giây)

    [Header("Cấu hình UI Cảnh Báo")]
    public GameObject hazardPrompt;     // Kéo thả GameObject chữ cảnh báo (WaterWarningText) vào đây

    private float damageTimer = 0f;
    private bool playerInWater = false;
    private PlayerControllerMap3 targetPlayer;

    private void Start()
    {
        // Chuẩn an toàn: Đảm bảo chữ cảnh báo luôn ẩn khi mới vào game
        if (hazardPrompt != null)
        {
            hazardPrompt.SetActive(false);
        }
    }

    private void Update()
    {
        // Nếu người chơi đang đứng trong nước độc và chưa chết
        if (playerInWater && targetPlayer != null && !targetPlayer.isDead)
        {
            damageTimer += Time.deltaTime;

            // Đạt đến mốc thời gian quy định thì trừ máu
            if (damageTimer >= tickInterval)
            {
                targetPlayer.ChangeHealth(-damagePerTick);
                damageTimer = 0f; // Reset bộ đếm nhịp tiếp theo
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            targetPlayer = collision.GetComponent<PlayerControllerMap3>();
            if (targetPlayer != null)
            {
                playerInWater = true;

                // CHUẨN THỊ TRƯỜNG: Bật UI thông báo ngay lập tức khi chạm chân vào nước
                if (hazardPrompt != null)
                {
                    hazardPrompt.SetActive(true);
                }

                // Vừa chạm chân vào nước độc là trừ luôn phát đầu tiên
                targetPlayer.ChangeHealth(-damagePerTick);
                damageTimer = 0f; // Bắt đầu tính giờ cho nhịp tiếp theo
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            playerInWater = false;
            targetPlayer = null;
            damageTimer = 0f; // Xóa bộ đếm khi đã thoát khỏi vùng nguy hiểm

            // CHUẨN THỊ TRƯỜNG: Tắt UI thông báo ngay lập tức khi đã thoát khỏi nước an toàn
            if (hazardPrompt != null)
            {
                hazardPrompt.SetActive(false);
            }
        }
    }
}