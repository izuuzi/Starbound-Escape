using UnityEngine;

public class Projectile5 : MonoBehaviour
{
    Rigidbody2D rigidbody2d;

    // Awake is called when the Projectile GameObject is instantiated
    void Awake()
    {
        rigidbody2d = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if(transform.position.magnitude > 100.0f)
        {
            Destroy(gameObject);
        }
    }

    public void Launch(Vector2 direction, float force)
    {
        rigidbody2d.AddForce(direction * force);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        EnemyController5 enemy = other.GetComponent<EnemyController5>();
        if (enemy != null)
        {
            // SỬA TẠI ĐÂY: Bắn trúng quái thì hủy quái luôn
            Destroy(enemy.gameObject);
        }

        Destroy(gameObject);
    }
    
    void OnCollisionEnter2D(Collision2D collision)
    {
        Destroy(gameObject);
    }
}