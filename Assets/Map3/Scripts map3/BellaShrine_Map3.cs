using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

[RequireComponent(typeof(CircleCollider2D))]
public class BellaShrine_Map3 : MonoBehaviour
{
    [Header("Cấu hình Đền Bella")]
    [Tooltip("Phần trăm máu hồi phục mỗi lần chạm nhịp Animation (0.1 = 10%)")]
    public float healPercentPerTick = 0.1f;
    [Tooltip("Thời gian đền duy trì trạng thái Mở (giây)")]
    public float activeDuration = 10.0f;

    [Header("Hệ Thống Âm Thanh (Nếu có)")]
    public AudioSource sfxAudioSource;
    public AudioClip shrineInteractSound;

    private Animator animator;
    private CircleCollider2D circleCollider;

    private bool isPlayerInRange = false;
    private bool isActive = false;
    private PlayerControllerMap3 playerScript;

    void Start()
    {
        animator = GetComponent<Animator>();
        circleCollider = GetComponent<CircleCollider2D>();
        if (circleCollider != null) circleCollider.isTrigger = true;
    }

    void Update()
    {
        // Khi người chơi đứng trong vùng, đền đang tắt, và bấm F -> Khởi động đền
        if (isPlayerInRange && !isActive && Keyboard.current.fKey.wasPressedThisFrame)
        {
            if (playerScript != null)
            {
                ActivateShrine();
            }
        }
    }

    void ActivateShrine()
    {
        isActive = true;
        if (playerScript != null) playerScript.HideInteractionPrompt();

        // Kích hoạt biến isOpen để Animator tự chuyển sang hoạt ảnh "Mở"
        if (animator != null) animator.SetBool("isOpen", true);

        if (sfxAudioSource != null && shrineInteractSound != null)
        {
            sfxAudioSource.PlayOneShot(shrineInteractSound);
        }

        if (playerScript != null)
        {
            playerScript.ShowGlobalNotification("✨ Đền Bella đã mở! Đứng trong vùng để hồi máu.", 2.5f);
        }

        // Bắt đầu đếm ngược thời gian tắt đền
        StartCoroutine(ShrineActiveRoutine());
    }

    IEnumerator ShrineActiveRoutine()
    {
        yield return new WaitForSeconds(activeDuration);

        isActive = false;

        // Chuyển Animator về trạng thái "Đóng"
        if (animator != null) animator.SetBool("isOpen", false);

        // Hiện lại hướng dẫn nếu người chơi vẫn đang đứng chờ
        if (isPlayerInRange && playerScript != null)
        {
            playerScript.ShowInteractionPrompt("Nhấn F để kích hoạt Đền Bella");
        }
    }

    // =========================================================================
    // HÀM GHIM VÀO ANIMATION EVENT: Kéo thanh thời gian tới Frame sáng nhất và chọn hàm này
    // =========================================================================
    public void AnimationEvent_HealPlayer()
    {
        if (isActive && isPlayerInRange && playerScript != null && !playerScript.isDead)
        {
            int healAmount = Mathf.CeilToInt(playerScript.maxHealth * healPercentPerTick);
            playerScript.ChangeHealth(healAmount);
            Debug.Log($"💚 [Nhịp Animation] Đền Bella đã hồi {healAmount} máu cho Player!");
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isPlayerInRange = true;
            playerScript = collision.GetComponent<PlayerControllerMap3>();

            if (!isActive && playerScript != null)
            {
                playerScript.ShowInteractionPrompt("Nhấn F để kích hoạt Đền Bella");
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isPlayerInRange = false;
            if (playerScript != null) playerScript.HideInteractionPrompt();
            playerScript = null;
        }
    }

    // [ĐÃ SỬA LỖI CS0117]: Chuyển từ DrawSolidSphere thành DrawSphere chuẩn của Unity
    private void OnDrawGizmos()
    {
        if (circleCollider != null)
        {
            Gizmos.color = new Color(0f, 1f, 0f, 0.15f);
            Gizmos.DrawSphere(transform.position, circleCollider.radius);
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(transform.position, circleCollider.radius);
        }
    }
}