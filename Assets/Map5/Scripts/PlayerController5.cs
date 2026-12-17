using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;
using UnityEngine.UI;



public class PlayerController5 : MonoBehaviour

{

    [Header("Movement & Input")]

    public InputAction MoveAction;

    public InputAction JumpAction;

    public InputAction AttackAction;

    public InputAction SkillAction;

    public InputAction ClimbAction;
    public Slider healthSlider;
    public bool isDead = false;
    Rigidbody2D rb;
   

    Rigidbody2D rigidbody2d;

    Vector2 move;

   

    public float speed = 3.0f;

    public float jumpForce = 12.0f;

    public float climbSpeed = 2.5f;



    [Header("Animation & Physics")]

    Animator animator;

    bool isGrounded;

    bool isClimbing;

    bool canClimb;

   

    public Transform groundCheck;

    public LayerMask groundLayer;  



    [Header("Health System")]

    public int maxHealth = 5;

    public int health { get { return currentHealth; } }

    int currentHealth;



    [Header("Invincibility")]

    public float timeInvincible = 2.0f;

    bool isInvincible;

    float damageCooldown;

    [Header("Climbing Settings")]
    public LayerMask ladderLayer;

    [Header("Sugar System")]
    private int sugarCount = 0; 
    public TMP_Text sugarText;

    // --- THÊM PHẦN NÀY ĐỂ ĐẾM SỐ QUÁI VẬT BỊ GIẾT ---
    [Header("Kill System")]
    private int killCount = 0;      // Biến lưu số quái đã giết
    public TMP_Text killCountText;  // Ô để kéo chữ "Quái đã diệt: 0" vào
    [Header("Lose UI Setup")]
    public GameObject loseScreenPanel; // Ô để kéo LosePanel ở Bước 1 vào
    



    void Start()

    {

        MoveAction.Enable();

        JumpAction.Enable();

        AttackAction.Enable();

        SkillAction.Enable();

        ClimbAction.Enable();
        rb = GetComponent<Rigidbody2D>();



        rigidbody2d = GetComponent<Rigidbody2D>();

        animator = GetComponent<Animator>();

        currentHealth = maxHealth;
        healthSlider.maxValue = maxHealth;
        healthSlider.value = currentHealth;

        UpdateSugarUI();
        UpdateKillUI();

    }



    void Update()

    {
        if (isDead) return;

        move = MoveAction.ReadValue<Vector2>();



        if (groundCheck != null)

            isGrounded = Physics2D.OverlapCircle(groundCheck.position, 0.6f, groundLayer);

        else

            isGrounded = true;



        // 3. Xử lý Nhảy

        // 3. Xử lý nhảy (Ép nhảy)

        if (JumpAction.WasPressedThisFrame() && !isClimbing)

        {

            // Cấp một lực đẩy thẳng lên, bỏ qua điều kiện isGrounded

            rigidbody2d.linearVelocity = new Vector2(rigidbody2d.linearVelocity.x, 0);

            rigidbody2d.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);

            Debug.Log("Đã thực hiện lực nhảy!");

        }



        // 4. Xử lý leo trèo

        if (canClimb && Mathf.Abs(move.y) > 0.1f) isClimbing = true;

        if (!canClimb) isClimbing = false;



        // 5. Trigger tấn công & kỹ năng

        if (AttackAction.WasPressedThisFrame()) animator.SetTrigger("Shoot1_2");

        if (SkillAction.WasPressedThisFrame()) animator.SetTrigger("Skill");



        // 6. Đồng bộ Animator

        if (animator != null)

        {

            animator.SetFloat("Speed", Mathf.Abs(move.x));

            animator.SetFloat("yVelocity", rigidbody2d.linearVelocity.y);

            animator.SetBool("isGrounded", isGrounded);

            animator.SetBool("isClimbing", isClimbing);

        }



        if (isInvincible)

        {

            damageCooldown -= Time.deltaTime;

            if (damageCooldown < 0) isInvincible = false;

        }



        if (!isClimbing) FlipCharacter();
        move = MoveAction.ReadValue<Vector2>();

    }



    void FixedUpdate()

    {

        if (isClimbing)

        {

            rigidbody2d.gravityScale = 0;

            rigidbody2d.linearVelocity = new Vector2(move.x * speed, move.y * climbSpeed);

        }

        else

        {

            // BẬT LẠI TRỌNG LỰC ĐỂ RƠI TỰ NHIÊN

            rigidbody2d.gravityScale = 3;



            // DI CHUYỂN BẰNG VELOCITY (Thay thế cho MovePosition bị lỗi)

            // Giữ nguyên linearVelocity.y để không làm mất lực nhảy/rơi tự do

            rigidbody2d.linearVelocity = new Vector2(move.x * speed, rigidbody2d.linearVelocity.y);

        }

    }



   public void ChangeHealth(int amount)
{
    if (isDead) return;

    if (amount < 0)
    {
        if (isInvincible) return;
        isInvincible = true;
        damageCooldown = timeInvincible;
        if (animator != null) animator.SetTrigger("Hit");
    }
    
    // Cập nhật giá trị máu
    currentHealth = Mathf.Clamp(currentHealth + amount, 0, maxHealth);

    // Cập nhật thanh máu Slider UI
    if (healthSlider != null) 
    {
        healthSlider.value = currentHealth;
    }

    // KIỂM TRA CHẾT: Nếu máu về 0 thì gọi hàm xử lý thua
    if (currentHealth <= 0)
    {
        PlayerDie();
    }
}



    void FlipCharacter()

    {

        Vector3 currentScale = transform.localScale;

        if (move.x > 0.1f) currentScale.x = 2.87f;

        else if (move.x < -0.1f) currentScale.x = -2.87f;

        transform.localScale = currentScale;

    }
   public void TakeDamage(int damageAmount)
{
    if (isDead || isInvincible) return; // Nếu đã chết hoặc đang bất tử thì bỏ qua

    isInvincible = true;
    damageCooldown = timeInvincible;
    currentHealth -= damageAmount;
    
    // Đảm bảo máu không dưới 0
    currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

    if (healthSlider != null) healthSlider.value = currentHealth;

    // KIỂM TRA CHẾT: Nếu máu về 0 thì gọi hàm xử lý thua
    if (currentHealth <= 0)
    {
        PlayerDie();
    }
    else
    {
        if (animator != null) animator.SetTrigger("Hit");
    }
}
        [Header("Attack Settings")]
        public Transform attackPoint;      // Kéo AttackPoint vào đây
        public float attackRange = 0.5f;   // Tầm đánh
        public LayerMask enemyLayers;      // Chọn Layer "Enemy" ở đây
        public int attackDamage = 1;       // Sát thương

        // Hàm này được gọi bởi Animation Event
        public void PerformAttack() 
        {
            // Quét một vòng tròn tại vị trí AttackPoint để tìm quái
            Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, enemyLayers);

            foreach (Collider2D enemy in hitEnemies)
            {
                // Kiểm tra xem quái có script EnemyController5 không
                EnemyController5 enemyScript = enemy.GetComponent<EnemyController5>();
                if (enemyScript != null)
                {
                    enemyScript.TakeDamage(attackDamage);
                    Debug.Log("Đã đánh trúng quái!");
                }
            }
        }
            void Die()
    {
        isDead = true; // Đánh dấu đã chết
        animator.SetTrigger("Death"); // Chạy animation chết
        rb.linearVelocity = Vector2.zero; // Dừng mọi di chuyển
        rb.bodyType = RigidbodyType2D.Static; // Đóng băng vị trí (nhân vật sẽ không thể di chuyển nữa)

        // Vô hiệu hóa Input để không thể nhảy/tấn công sau khi chết
        MoveAction.Disable();
        JumpAction.Disable();
        AttackAction.Disable();
    }
    void OnDrawGizmosSelected()
{
    if (attackPoint == null) return;
    Gizmos.DrawWireSphere(attackPoint.position, attackRange);
}
private void OnTriggerEnter2D(Collider2D collision)
    {
        // Kiểm tra nếu chạm vào thang
        if (((1 << collision.gameObject.layer) & ladderLayer) != 0)
        {
            canClimb = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        // Rời khỏi thang
        if (((1 << collision.gameObject.layer) & ladderLayer) != 0)
        {
            canClimb = false;
            isClimbing = false; // Thoát chế độ leo
            rigidbody2d.gravityScale = 3; // Bật lại trọng lực
        }
    }
    public void AddSugar(int amount)
    {
        sugarCount += amount;
        UpdateSugarUI();
    }

    void UpdateSugarUI()
    {
        if (sugarText != null) sugarText.text = "Đường : " + sugarCount;
    }

    // --- THÊM 2 HÀM NÀY ĐỂ XỬ LÝ ĐIỂM DIỆT QUÁI ---
    public void AddKill(int amount)
    {
        killCount += amount; // Tăng số lượng quái đã chết
        UpdateKillUI();      // Cập nhật lên màn hình ngay lập tức
    }

    void UpdateKillUI()
    {
        if (killCountText != null)
        {
            killCountText.text = "Quái đã diệt: " + killCount;
        }
    }
    void PlayerDie()
{
    if (isDead) return; // Nếu đã chạy hàm này rồi thì không chạy lại nữa
    isDead = true;      // Đánh dấu nhân vật đã chết

    if (animator != null) animator.SetTrigger("Death"); // Chạy animation chết
    Debug.Log("Nhân vật đã hết máu! Hiện màn hình THUA.");

    // Dừng mọi chuyển động vật lý của nhân vật
    if (rigidbody2d != null)
    {
        rigidbody2d.linearVelocity = Vector2.zero; 
        rigidbody2d.bodyType = RigidbodyType2D.Static; 
    }

    // Khóa phím, không cho người chơi bấm di chuyển hay tấn công nữa
    MoveAction.Disable();
    JumpAction.Disable();
    AttackAction.Disable();

    // CHÍNH LÀ LỆNH NÀY: Bật màn hình thua hiện lên đè lên màn hình game luôn
    if (loseScreenPanel != null)
    {
        loseScreenPanel.SetActive(true);
    }

    // Đóng băng toàn bộ game lại (Quái vật ngừng đi lại)
    Time.timeScale = 0f; 
}
}

