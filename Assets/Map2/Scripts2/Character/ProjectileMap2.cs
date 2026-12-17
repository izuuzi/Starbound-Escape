using UnityEngine;

public class ProjectileMap2 : MonoBehaviour
{
    private float damage;
    private Vector2 direction;
    private float speed = 15f; // Tốc độ đạn bay (có thể tùy chỉnh)
    private Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    /// <summary>
    /// Hàm kích hoạt đạn bay từ PlayerControllerMap2
    /// </summary>
    public void Launch(Vector2 shootDirection, float force)
    {
        this.direction = shootDirection.normalized;

        // Nếu bạn muốn dùng lực addForce giống code cũ:
        // rb.AddForce(direction * force);

        // Hoặc dùng linearVelocity để đạn bay mượt và ổn định cố định như code mẫu:
        rb.linearVelocity = direction * speed;

        // Tự hủy sau 3 giây nếu không chạm vào bất cứ thứ gì để tránh tốn tài nguyên
        Destroy(gameObject, 3f);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Kiểm tra va chạm với Kẻ địch trong Map 2
        EnemyControllerMap2 enemy = collision.collider.GetComponent<EnemyControllerMap2>();
        if (enemy == null)
        {
            enemy = collision.collider.GetComponentInParent<EnemyControllerMap2>();
        }

        if (enemy != null)
        {
            // Kích hoạt hàm xử lý/tiêu diệt quái vật chuẩn của Map 2
            enemy.Fix();

            // Xóa viên đạn ngay sau khi bắn trúng quái
            Destroy(gameObject);
        }
        // Kiểm tra va chạm với Mặt đất/Tường để hủy đạn
        else if (collision.gameObject.layer == LayerMask.NameToLayer("Ground"))
        {
            Destroy(gameObject);
        }
    }
}