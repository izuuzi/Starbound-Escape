using UnityEngine;
using UnityEngine.SceneManagement; // Thư viện bắt buộc để quản lý chuyển màn/reset game

public class DeadZone : MonoBehaviour
{
    // Hàm này của Unity sẽ tự động chạy khi có thứ gì đó chạm vào vùng Trigger
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Kiểm tra xem vật vừa rơi xuống có mang Tag là "Player" hay không
        if (collision.CompareTag("Player"))
        {
            // Nếu đúng là Player, tải lại màn chơi hiện tại (Reset game)
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}