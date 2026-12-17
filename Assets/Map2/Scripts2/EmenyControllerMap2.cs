using UnityEngine;

public class EnemyControllerMap2 : MonoBehaviour
{
    // Public variables
    [Header("Cấu hình Di Chuyển")]
    public float speed = 2.0f;
    [Tooltip("Tích chọn nếu muốn quái đi tuần tra theo trục dọc (Lên/Xuống). Bỏ tích để đi trục ngang (Trái/Phải)")]
    public bool vertical;
    public float changeTime = 3.0f;

    // Private variables
    private Rigidbody2D rigidbody2d;
    private Animator animator;
    private float timer;
    private int direction = 1;
    private bool broken = true;

    void Start()
    {
        rigidbody2d = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        timer = changeTime;
    }

    void Update()
    {
        if (!broken) return; // Nếu quái đã bị hạ gục thì không đếm giờ nữa

        timer -= Time.deltaTime;

        if (timer < 0)
        {
            direction = -direction;
            timer = changeTime;
        }
    }

    void FixedUpdate()
    {
        // Nếu quái đã bị bắn trúng (broken = false), dừng di chuyển hoàn toàn
        if (!broken) return;

        Vector2 position = rigidbody2d.position;

        if (vertical)
        {
            position.y = position.y + speed * direction * Time.deltaTime;
            if (animator != null)
            {
                animator.SetFloat("Move X", 0);
                animator.SetFloat("Move Y", direction);
            }
        }
        else
        {
            position.x = position.x + speed * direction * Time.deltaTime;
            if (animator != null)
            {
                animator.SetFloat("Move X", direction);
                animator.SetFloat("Move Y", 0);
            }
        }

        rigidbody2d.MovePosition(position);
    }

    // XỬ LÝ KHI QUÁI ĐỤNG ĐỘ NGƯỜI CHƠI (Gây sát thương)
    void OnTriggerEnter2D(Collider2D other)
    {
        // ĐỒNG BỘ: Đổi thành PlayerControllerMap2 để nhận diện đúng nhân vật Map 2 của bạn
        PlayerControllerMap2 player = other.gameObject.GetComponent<PlayerControllerMap2>();

        if (player != null)
        {
            player.ChangeHealth(-1); // Trừ 1 máu của người chơi khi va chạm
        }
    }

    // HÀM ĐƯỢC GỌI TỪ SCRIPT ĐẠN (ProjectileMap2) KHI BẮN TRÚNG QUÁI
    public void Fix()
    {
        broken = false;

        // Tắt giả lập vật lý để quái không va chạm hay cản đường người chơi nữa
        if (rigidbody2d != null) rigidbody2d.simulated = false;

        // Kích hoạt hoạt ảnh biến mất/bị tiêu diệt (Đảm bảo Animator của Quái có Trigger tên là "Fixed")
        if (animator != null) animator.SetTrigger("Fixed");
    }
}