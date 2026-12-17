using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Collider2D))]
public class MessageNote_Map3 : MonoBehaviour
{
    [Header("Nội Dung Mẩu Giấy (Chỉnh sửa trực tiếp tại đây)")]
    [TextArea(5, 10)]
    public string noteContent = "Nhập nội dung lời nhắn hoặc chỉ dẫn vào đây...\nBạn có thể xuống dòng thoải mái!";

    [Header("Cấu Hình Bảng Tương Tác")]
    public float interactionRadius = 1.5f;
    public string promptText = "Nhấn F để đọc lời nhắn";

    private bool isPlayerInRange = false;
    private PlayerControllerMap3 player;

    void Start()
    {
        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.isTrigger = true;
    }

    void Update()
    {
        if (isPlayerInRange && player != null)
        {
            if (Keyboard.current.fKey.wasPressedThisFrame)
            {
                Debug.Log($"🔑 KHÓA PHÍM F: Đã nhận diện bấm phím F tại mẩu giấy! Trạng thái đang đọc của Player: {player.isReading}");
                if (!player.isReading)
                {
                    player.ShowPaperNote(noteContent);
                }
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Debug.Log("🚪 VẬT LÝ VA CHẠM: Người chơi đã bước vào vùng Trigger của mẩu giấy thành công!");
            isPlayerInRange = true;
            player = collision.GetComponent<PlayerControllerMap3>();

            if (player != null && !player.isReading)
            {
                player.ShowInteractionPrompt(promptText);
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Debug.Log("🚪 VẬT LÝ VA CHẠM: Người chơi đã rời khỏi vùng Trigger của mẩu giấy.");
            isPlayerInRange = false;
            if (player != null)
            {
                if (player.isReading)
                {
                    player.HidePaperNote();
                }
                player.HideInteractionPrompt();
            }
            player = null;
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, interactionRadius);
    }
}