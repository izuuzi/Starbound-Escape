using UnityEngine;

public class LevelExit5 : MonoBehaviour
{
    [Header("Win Conditions")]
    public int requiredSugar = 10;     // Số đường cần thiết để win
    public int requiredKills = 5;      // Số quái cần giết để win

    private int currentSugar = 0;
    private int currentKills = 0;

    [Header("UI Setup")]
    public GameObject winScreenPanel;  // Ô để kéo WinPanel vào

    void Start()
    {
        // Ẩn màn hình Win lúc mới vào game
        if (winScreenPanel != null)
        {
            winScreenPanel.SetActive(false);
        }
    }

    // Hàm này gọi từ vật phẩm khi nhặt Đường
    public void CollectItem()
    {
        currentSugar++;
    }

    // Hàm này gọi từ EnemyController5 khi quái chết
    public void RegisterKill()
    {
        currentKills++;
    }

    // --- ĐOẠN CODE XỬ LÝ VA CHẠM VỚI CỬA ---
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Kiểm tra xem vật chạm vào cửa có phải là người chơi (Player) không
        if (other.CompareTag("Player"))
        {
            Debug.Log($"Chạm cửa! Hiện tại có: Đường {currentSugar}/{requiredSugar} | Quái {currentKills}/{requiredKills}");
            // CHỈ KHI ĐỦ CẢ 2 ĐIỀU KIỆN THÌ MỚI BẬT MÀN WIN
            if (currentSugar >= requiredSugar && currentKills >= requiredKills)
            {
                WinGame();
            }
            else
            {
                Debug.Log("Chưa đủ điều kiện (10 đường, 5 quái) nên chưa cho Win!");
            }
        }
    }

    void WinGame()
    {
        if (winScreenPanel != null)
        {
            winScreenPanel.SetActive(true); // Hiện bảng chữ Win lên màn hình game luôn
        }

        Time.timeScale = 0f; // Đóng băng game lại khi thắng
    }
}