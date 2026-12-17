using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerControllerMap2 : MonoBehaviour
{
    // Variables related to player character movement
    public InputAction MoveAction;
    public InputAction JumpAction;
    private Rigidbody2D rigidbody2d;
    private Vector2 move;
    public float jumpForce = 6.5f;

    // Các thành phần kết nối chỉ số mới
    private PlayerStatsMap2 stats;

    // Variables related to the health system
    public int maxHealth = 5;
    private int currentHealth;
    public int health { get { return currentHealth; } }

    // Variables related to temporary invincibility
    public float timeInvincible = 2.0f;
    private bool isInvincible;
    private float damageCooldown;

    // Variables related to animation
    private Animator animator;
    private Vector2 moveDirection = new Vector2(1, 0);

    // Variables related to projectiles
    public GameObject projectilePrefab;
    public InputAction LaunchAction;

    [Header("Mảnh Vỡ Khi Chết (Bài Tập Nhóm Map 2)")]
    public GameObject hatPrefab;
    public GameObject gunPrefab;
    public Transform spawnPoint;
    private bool isDead = false;

    [Header("Cấu hình Độ Cao Cho Đạn")]
    public float bulletOffsetY = 0.25f;

    private SpriteRenderer spriteRenderer;

    [Header("Kiểm tra Mặt Đất (Hộp Dẹt Tối Ưu)")]
    public LayerMask groundLayer;
    public Vector2 checkSize = new Vector2(0.3f, 0.15f);
    public Vector2 footerOffset = new Vector2(0, -0.65f);
    private bool isGrounded;
    private float jumpCooldownTimer = 0f;

    [Header("Cấu hình Leo Thang")]
    public LayerMask ladderLayer;
    public float climbSpeed = 3.0f;
    private bool isNearLadder;
    private bool isClimbing;
    private float defaultGravity;

    [Header("Cấu hình Chém Cận Chiến (Slash)")]
    public InputAction SlashAction;
    [Tooltip("Vị trí tâm vòng tròn chém (thường dùng một Empty GameObject đặt phía trước người)")]
    public Transform attackPoint;
    [Tooltip("Bán kính vòng tròn quét sát thương kiếm chém")]
    public float attackRange = 0.8f;
    [Tooltip("Layer của quái để kiếm chém nhận diện")]
    public LayerMask enemyLayer;

    [Header("Hệ thống Đạn dược & Nạp đạn bổ sung")]
    public int maxAmmo = 5;
    private int currentAmmo;
    public float reloadDuration = 2f;
    private float reloadTimer;
    private bool isReloading;
    public float noUseDuration = 3f;
    private float noUseTimer;

    void Start()
    {
        MoveAction.Enable();
        LaunchAction.Enable();
        SlashAction.Enable();
        if (JumpAction != null) JumpAction.Enable();

        rigidbody2d = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        stats = GetComponent<PlayerStatsMap2>(); // Lấy bộ chỉ số

        currentHealth = maxHealth;
        currentAmmo = maxAmmo; // Khởi tạo đạn
        defaultGravity = rigidbody2d.gravityScale;

        UpdateAmmoUI();
    }

    void Update()
    {
        if (isDead) return;

        move = MoveAction.ReadValue<Vector2>();

        if (!Mathf.Approximately(move.x, 0.0f))
        {
            moveDirection.Set(move.x, 0f);
            moveDirection.Normalize();
        }

        // ĐỒNG BỘ HOẠT ẢNH CHẠY (Sử dụng stats.MoveSpeed thay cho speed cũ)
        float currentSpeed = stats != null ? stats.MoveSpeed : 4.0f;
        if (Mathf.Abs(move.x) > 0.01f && !isClimbing)
        {
            animator.SetFloat("Speed", Mathf.Abs(move.x) * currentSpeed);
        }
        else
        {
            animator.SetFloat("Speed", 0f);
        }

        // BỘ ĐẾM GIỜ CHỐNG KẸT MẶT ĐẤT
        if (jumpCooldownTimer > 0)
        {
            jumpCooldownTimer -= Time.deltaTime;
            isGrounded = false;
        }
        else
        {
            CheckGroundStatus();
        }

        animator.SetBool("isGrounded", isGrounded);

        // LOGIC LEO THANG
        bool pressingUpOrDown = false;
        if (Keyboard.current != null)
        {
            if (Keyboard.current.wKey.isPressed || Keyboard.current.sKey.isPressed ||
                Keyboard.current.upArrowKey.isPressed || Keyboard.current.downArrowKey.isPressed)
            {
                pressingUpOrDown = true;
            }
        }

        if (isNearLadder && (Mathf.Abs(move.y) > 0.1f || pressingUpOrDown))
        {
            isClimbing = true;
        }

        if (!isNearLadder)
        {
            isClimbing = false;
        }
        animator.SetBool("isClimbing", isClimbing);

        // XỬ LÝ LỆNH NHẢY 
        bool jumpPressed = (JumpAction != null && JumpAction.WasPressedThisFrame());
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame) jumpPressed = true;

        if (jumpPressed && (isGrounded || isClimbing))
        {
            isClimbing = false;
            rigidbody2d.linearVelocity = new Vector2(rigidbody2d.linearVelocity.x, jumpForce);
            isGrounded = false;
            jumpCooldownTimer = 0.12f;
        }

        if (!isClimbing)
        {
            if (isGrounded) animator.SetFloat("yVelocity", 0f);
            else animator.SetFloat("yVelocity", rigidbody2d.linearVelocity.y);
        }

        // LẬT MẶT VÀ XOAY TÂM TẤN CÔNG
        if (spriteRenderer != null && !isClimbing)
        {
            if (move.x > 0.1f)
            {
                spriteRenderer.flipX = false;
                if (attackPoint != null && attackPoint.localPosition.x < 0)
                    attackPoint.localPosition = new Vector3(-attackPoint.localPosition.x, attackPoint.localPosition.y, attackPoint.localPosition.z);
            }
            else if (move.x < -0.1f)
            {
                spriteRenderer.flipX = true;
                if (attackPoint != null && attackPoint.localPosition.x > 0)
                    attackPoint.localPosition = new Vector3(-attackPoint.localPosition.x, attackPoint.localPosition.y, attackPoint.localPosition.z);
            }
        }

        if (isInvincible)
        {
            damageCooldown -= Time.deltaTime;
            if (damageCooldown < 0) isInvincible = false;
        }

        // LOGIC NẠP ĐẠN TỰ ĐỘNG & KIỂM TRA BẮN
        HandleReloadLogic();

        if (LaunchAction.WasPressedThisFrame())
        {
            if (currentAmmo > 0 && !isReloading)
            {
                Launch();
            }
        }

        // CHÉM CẬN CHIẾN
        if (SlashAction.WasPressedThisFrame() || (Keyboard.current != null && Keyboard.current.fKey.wasPressedThisFrame))
        {
            PerformSlashAttack();
        }

        // ĐỒNG BỘ TỐC ĐỘ HOẠT ẢNH VỚI ATTACK SPEED MULTIPLIER
        if (animator != null && stats != null)
        {
            animator.speed = stats.AttackSpeedMultiplier;
        }
    }

    void FixedUpdate()
    {
        if (isDead) return;
        CheckLadderStatus();

        float currentSpeed = stats != null ? stats.MoveSpeed : 4.0f;

        if (isClimbing)
        {
            rigidbody2d.gravityScale = 0f;
            rigidbody2d.linearVelocity = new Vector2(move.x * currentSpeed, move.y * climbSpeed);
        }
        else
        {
            rigidbody2d.gravityScale = defaultGravity;
            rigidbody2d.linearVelocity = new Vector2(move.x * currentSpeed, rigidbody2d.linearVelocity.y);
        }
    }

    void HandleReloadLogic()
    {
        if (isReloading)
        {
            reloadTimer += Time.deltaTime;
            if (reloadTimer >= reloadDuration)
            {
                currentAmmo = maxAmmo;
                isReloading = false;
                UpdateAmmoUI();
            }
            return;
        }

        if (currentAmmo < maxAmmo)
        {
            noUseTimer += Time.deltaTime;
            if (noUseTimer >= noUseDuration)
            {
                StartReload();
            }
        }
    }

    void StartReload()
    {
        isReloading = true;
        reloadTimer = 0f;
        UpdateAmmoUI();
    }

    void UpdateAmmoUI()
    {
        if (UIManager.Instance != null)
        {
            UIManager.Instance.UpdatePlayerAmmo(currentAmmo, maxAmmo, isReloading);
        }
    }

    void CheckGroundStatus()
    {
        Vector2 checkPos = (Vector2)transform.position + footerOffset;
        Collider2D hit = Physics2D.OverlapBox(checkPos, checkSize, 0f, groundLayer);
        isGrounded = hit != null;
    }

    void CheckLadderStatus()
    {
        isNearLadder = Physics2D.OverlapCircle(transform.position, 0.2f, ladderLayer);
    }

    void Launch()
    {
        if (projectilePrefab == null) return;

        currentAmmo--;
        noUseTimer = 0f;
        UpdateAmmoUI();

        Vector3 spawnPos = new Vector3(rigidbody2d.position.x, rigidbody2d.position.y + bulletOffsetY, 0);
        GameObject projectileObject = Instantiate(projectilePrefab, spawnPos, Quaternion.identity);

        ProjectileMap2 projectile = projectileObject.GetComponent<ProjectileMap2>();
        if (projectile != null)
        {
            Vector2 shootDir = spriteRenderer != null && spriteRenderer.flipX ? Vector2.left : Vector2.right;
            projectile.Launch(shootDir, 300);
        }
        animator.SetTrigger("Launch");

        if (currentAmmo == 0) StartReload();
    }

    void PerformSlashAttack()
    {
        if (animator != null) animator.SetTrigger("slash");
        if (attackPoint == null) return;

        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, enemyLayer);
        foreach (Collider2D enemyCollider in hitEnemies)
        {
            EnemyControllerMap2 enemy = enemyCollider.GetComponent<EnemyControllerMap2>();
            if (enemy != null)
            {
                enemy.Fix();
            }
        }
    }

    public void ChangeHealth(int amount)
    {
        if (amount < 0)
        {
            if (isInvincible) return;
            isInvincible = true;
            damageCooldown = timeInvincible;
        }
        currentHealth = Mathf.Clamp(currentHealth + amount, 0, maxHealth);

        if (UIManager.Instance != null)
        {
            UIManager.Instance.UpdatePlayerHealth(currentHealth, maxHealth);
        }

        if (currentHealth <= 0 && !isDead) Die();
    }

    void Die()
    {
        isDead = true;
        MoveAction.Disable();
        LaunchAction.Disable();
        SlashAction.Disable();
        if (JumpAction != null) JumpAction.Disable();
        animator.SetTrigger("die");
        rigidbody2d.bodyType = RigidbodyType2D.Static;
        if (GetComponent<Collider2D>() != null) GetComponent<Collider2D>().enabled = false;

        Vector3 spawnPos = spawnPoint != null ? spawnPoint.position : transform.position;

        if (hatPrefab != null)
        {
            GameObject hat = Instantiate(hatPrefab, spawnPos, Quaternion.identity);
            Rigidbody2D hatRb = hat.GetComponent<Rigidbody2D>();
            if (hatRb != null)
            {
                hatRb.AddForce(new Vector2(Random.Range(-2.5f, 2.5f), 5.5f), ForceMode2D.Impulse);
                hatRb.AddTorque(Random.Range(-12f, 12f), ForceMode2D.Impulse);
            }
        }

        if (gunPrefab != null)
        {
            GameObject gun = Instantiate(gunPrefab, spawnPos, Quaternion.identity);
            Rigidbody2D gunRb = gun.GetComponent<Rigidbody2D>();
            if (gunRb != null)
            {
                gunRb.AddForce(new Vector2(Random.Range(-3f, 3f), 4.5f), ForceMode2D.Impulse);
                gunRb.AddTorque(Random.Range(-10f, 10f), ForceMode2D.Impulse);
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireCube((Vector2)transform.position + footerOffset, checkSize);

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, 0.2f);

        if (attackPoint != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(attackPoint.position, attackRange);
        }
    }
}