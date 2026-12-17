using UnityEngine;

public class BossController5 : MonoBehaviour 
{
    [Header("Settings")]
    public float speed = 2.5f;          // Tốc độ đuổi theo
    public float attackRange = 1.5f;    // Khoảng cách để tấn công
    public float detectionRange = 7.0f; // Khoảng cách phát hiện người chơi
    
    [Header("References")]
    public Transform player;            // Kéo nhân vật vào đây
    //public BossHealthBar5 healthBar;

    public int maxHealth = 10;
    private int currentHealth;
    private bool isChasing = false;

    void Start()
    {
        currentHealth = maxHealth;
        // Nếu bạn không kéo tay, nó sẽ tự tìm Player có tag "Player"
        if (player == null) player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    void Update()
    {
        if (player == null) return;

        float distance = Vector2.Distance(transform.position, player.position);

        // 1. Kiểm tra nếu trong vùng phát hiện
        if (distance < detectionRange)
        {
            isChasing = true;
        }

        // 2. Nếu đang đuổi theo
        if (isChasing)
        {
            if (distance > attackRange)
            {
                // Di chuyển Boss về phía Player
                Vector2 direction = (player.position - transform.position).normalized;
                transform.position = Vector2.MoveTowards(transform.position, player.position, speed * Time.deltaTime);
                
                // Lật hướng Boss theo hướng đi
                if (direction.x > 0) transform.localScale = new Vector3(1, 1, 1);
                else transform.localScale = new Vector3(-1, 1, 1);
            }
            else
            {
                // Gọi hàm đánh ở đây (ví dụ: Attack())
                Debug.Log("Boss đang tấn công!");
            }
        }
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
      //  if (healthBar != null) healthBar.UpdateHealth(currentHealth, maxHealth);
        if (currentHealth <= 0) Die();
    }

    void Die()
    {
        Destroy(gameObject);
    }
}