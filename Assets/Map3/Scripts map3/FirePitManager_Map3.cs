using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class FirePitManager_Map3 : MonoBehaviour
{
    [Header("Thời Gian Cháy")]
    public float currentFireTime = 0f;
    public float maxFireTime = 30f;
    public float timePerWood = 10f;

    [Header("Cấu hình Hoạt ảnh (Animator)")]
    public Animator fireAnimator;    // Kéo component Animator vào đây

    [Header("UI Text Hiển Thị")]
    public TMP_Text fireTimerText;

    private bool isPlayerInRange = false;
    private PlayerControllerMap3 player;

    void Start()
    {
        // Kiểm tra nếu quên chưa kéo Animator vào
        if (fireAnimator == null) fireAnimator = GetComponent<Animator>();

        UpdateVisual_Map3(); // Cập nhật trạng thái lúc đầu game
    }

    void Update()
    {
        // 1. Logic đếm ngược
        if (currentFireTime > 0)
        {
            currentFireTime -= Time.deltaTime;
            if (currentFireTime < 0) currentFireTime = 0;

            // Cập nhật hoạt ảnh liên tục để kiểm tra lúc lửa tắt
            UpdateVisual_Map3();
        }

        // 2. UI Text (giữ nguyên)
        if (isPlayerInRange && fireTimerText != null)
        {
            if (currentFireTime > 0)
                fireTimerText.text = "Lửa còn: " + Mathf.CeilToInt(currentFireTime) + " giây";
            else
                fireTimerText.text = "Lò đã tắt! Nhấn F để nạp củi";
        }

        // 3. Nạp củi (giữ nguyên)
        if (isPlayerInRange && Keyboard.current.fKey.wasPressedThisFrame)
        {
            if (player != null && player.woodCount > 0)
            {
                player.woodCount--;
                player.AddWood_Map3(0);

                currentFireTime = Mathf.Min(currentFireTime + timePerWood, maxFireTime);
                UpdateVisual_Map3(); // Đổi hình sang cháy ngay lập tức
                Debug.Log("🔥 Đã nạp củi! Thời gian lửa hiện tại của lò này: " + currentFireTime);
            }
            else if (player != null && player.woodCount <= 0)
            {
                Debug.Log("❌ Bạn không có đủ củi để nạp!");
            }
        }
    }

    // --- HÀM ĐƯỢC CẬP NHẬT: Không đổi Sprite mà đổi Bool của Animator ---
    void UpdateVisual_Map3()
    {
        if (fireAnimator == null) return;

        if (currentFireTime > 0)
        {
            // Nếu đang cháy -> Bật hoạt ảnh lửa
            // Code sẽ ra lệnh: "Trong Animator, tìm cái bool tên là 'isBurning' và set nó bằng true"
            fireAnimator.SetBool("isBurning", true);
        }
        else
        {
            // Nếu tắt lửa -> Tắt hoạt ảnh, về lại hình tuyết phủ
            fireAnimator.SetBool("isBurning", false);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isPlayerInRange = true;
            player = collision.GetComponent<PlayerControllerMap3>();
            if (fireTimerText != null) fireTimerText.gameObject.SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isPlayerInRange = false;
            player = null;
            if (fireTimerText != null) fireTimerText.gameObject.SetActive(false);
        }
    }
}