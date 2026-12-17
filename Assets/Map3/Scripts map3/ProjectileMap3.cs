using UnityEngine;

public class ProjectileMap3 : MonoBehaviour
{
    Rigidbody2D rigidbody2d;
    private SpriteRenderer spriteRenderer;
    private int damage;

    void Awake()
    {
        rigidbody2d = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        if (transform.position.magnitude > 100.0f)
        {
            Destroy(gameObject);
        }
    }

    public void Launch(Vector2 direction, float force, int damageAmount)
    {
        if (rigidbody2d == null) rigidbody2d = GetComponent<Rigidbody2D>();
        rigidbody2d.AddForce(direction * force);
        this.damage = damageAmount;

        if (spriteRenderer != null)
        {
            spriteRenderer.flipX = (direction.x < 0);
        }
    }

    // Hoạt động khi viên đạn có đánh dấu "Is Trigger"
    void OnTriggerEnter2D(Collider2D other)
    {
        // 1. Không tự va chạm với người bắn
        if (other.CompareTag("Player")) return;

        // 2. Trúng quái Golem
        Golem_Map3 golem = other.GetComponent<Golem_Map3>();
        if (golem != null)
        {
            golem.TakeDamage(damage);
            Destroy(gameObject);
            return;
        }

        // 3. Chạm mặt đất/tường thì nổ đạn (Tên Layer của bạn phải là Ground)
        if (other.gameObject.layer == LayerMask.NameToLayer("Ground"))
        {
            Destroy(gameObject);
        }
    }

    // Hoạt động dự phòng nếu bạn không dùng "Is Trigger"
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player")) return;

        Golem_Map3 golem = collision.gameObject.GetComponent<Golem_Map3>();
        if (golem != null)
        {
            golem.TakeDamage(damage);
        }
        Destroy(gameObject);
    }
}