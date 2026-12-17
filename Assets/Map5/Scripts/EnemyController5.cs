using UnityEngine;

public class EnemyController5 : MonoBehaviour
{
    [Header("Settings")]
    public float speed = 2.0f;
    public float detectionRange = 10.0f; 
    public float attackRange = 1.5f;     
    public float attackCooldown = 2.0f;  
    public int damageToPlayer = 1;
    public int health = 3;
    public int maxHealth = 3;

    private Transform playerTransform;
    private Rigidbody2D rb;
    private Animator animator;
    private EnemyHealthBar5 healthBar; // Khai báo thanh máu
    private float nextAttackTime;
    private bool isDead = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        healthBar = GetComponent<EnemyHealthBar5>(); // Lấy script thanh máu
        
        // Tìm Player bằng Tag
        GameObject player = GameObject.FindWithTag("Player");
        if (player != null) playerTransform = player.transform;

        // Khởi tạo máu và thanh máu
        health = maxHealth; 
        if (healthBar != null) healthBar.Setup(maxHealth);
    }

    void Update()
    {
        if (isDead) return;

        PlayerController5 playerScript = playerTransform?.GetComponent<PlayerController5>();
        
        // Nếu player đã chết, quái dừng ngay lập tức
        if (playerScript != null && playerScript.isDead) 
        {
            rb.linearVelocity = Vector2.zero;
            animator.SetBool("isMoving", false);
            return;
        }

        if (playerTransform == null) return;

        float distanceToPlayer = Vector2.Distance(transform.position, playerTransform.position);

        if (distanceToPlayer <= attackRange)
        {
            // Tấn công
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            animator.SetBool("isMoving", false);

            if (Time.time >= nextAttackTime)
            {
                animator.SetTrigger("Shoot"); 
                DamagePlayer(); 
                nextAttackTime = Time.time + attackCooldown;
            }
        }
        else if (distanceToPlayer <= detectionRange)
        {
            // Đuổi theo
            MoveTowardsPlayer();
        }
        else
        {
            // Dừng nếu quá xa
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            animator.SetBool("isMoving", false);
        }
    }

    void MoveTowardsPlayer()
    {
        Vector2 direction = (playerTransform.position - transform.position).normalized;
        rb.linearVelocity = new Vector2(direction.x * speed, rb.linearVelocity.y);
        
        animator.SetBool("isMoving", true);
        transform.localScale = new Vector3(direction.x > 0 ? Mathf.Abs(transform.localScale.x) : -Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Kiểm tra đạn HOẶC vùng đánh của kiếm
        if ((other.CompareTag("Projectile") || other.CompareTag("PlayerAttack")) && !isDead)
        {
            TakeDamage(1);
            if (other.CompareTag("Projectile")) Destroy(other.gameObject); 
        }
    }

    public void TakeDamage(int damage)
    {
        Debug.Log("Quái nhận sát thương!"); 
    
        if (isDead) return;

        health -= damage;
        
        // Cập nhật thanh máu
        if (healthBar != null) healthBar.UpdateHealthBar(health);

        if (health <= 0)
        {
            Die();
        }
        else
        {
            animator.SetTrigger("Hit"); 
        }
    }

    void DamagePlayer()
    {
        if (playerTransform != null)
        {
            PlayerController5 player = playerTransform.GetComponent<PlayerController5>();
            if (player != null) player.TakeDamage(damageToPlayer);
        }
    }

    void Die()
    {
        isDead = true;
        animator.SetTrigger("Death");
        rb.linearVelocity = Vector2.zero;
        
        // Chỉ kích hoạt hệ thống đếm số mạng giết gán vào Player
        if (playerTransform != null)
        {
            PlayerController5 player = playerTransform.GetComponent<PlayerController5>();
            if (player != null)
            {
                // ĐÃ XÓA dòng cộng điểm Đường ở đây!
                player.AddKill(1); // Chỉ cộng số lượng Quái Đã Diệt lên màn hình
            }
        }

        // Tắt thanh máu khi quái gục xuống
        if (healthBar != null) healthBar.gameObject.SetActive(false); 
    }
}