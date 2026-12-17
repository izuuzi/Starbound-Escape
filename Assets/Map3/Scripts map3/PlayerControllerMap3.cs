using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;

public class PlayerControllerMap3 : MonoBehaviour
{
    // --- DI CHUYỂN & HÀNH ĐỘNG ---
    public InputAction MoveAction;
    public InputAction JumpAction;
    public InputAction ShootAction;
    public InputAction SkillAction;

    Rigidbody2D rigidbody2d;
    Vector2 move;
    Animator animator;
    private SpriteRenderer spriteRenderer;

    [Header("Base Stats")]
    public int maxHealth = 100;
    public float speed = 8.0f;
    public float jumpForce = 10.0f;
    public int maxJumps = 1;
    public int shootDamage = 20;
    public int skillDamage = 40;
    public float regenRate = 1.0f;

    private int currentHealth;

    [Header("UI Hệ Thống Máu, Kinh Tế")]
    public Slider playerHealthSlider;
    public TMP_Text goldText;

    [Header("Economy System")]
    public int gold = 100;

    [Header("UI Thông Báo Toàn Cục")]
    public TMP_Text globalNotificationText;
    private float notificationTimer = 0f;

    [Header("Hệ Thống Nhiệm Vụ")]
    public bool hasKey1 = false;
    public bool hasKey2 = false;
    public bool hasKey3 = false;

    [Header("Thống kê Chỉ số trận đấu")]
    public int monstersKilledCount_Map3 = 0;
    public int itemsCollectedCount_Map3 = 0;

    [Header("Hệ Thống Âm Thanh Người Chơi")]
    public AudioSource sfxAudioSource;
    public AudioClip shootSoundClip;
    public AudioClip skillSoundClip;
    public AudioClip deathSoundClip;
    public AudioClip landSoundClip;

    [Header("UI Đọc Thư / Bảng Chỉ Dẫn")]
    public GameObject paperNotePanel;
    public TMP_Text paperNoteText;
    public bool isReading = false;

    private bool justOpenedNote = false;

    // --- CHIẾN ĐẤU & SÁT THƯƠNG ---
    public float timeInvincible = 2.0f;
    private bool isInvincible;
    private float damageCooldown;
    public bool isDead = false;

    [Header("Cấu Hình Vũ Khí, Đạn")]
    public GameObject projectilePrefab;
    public Transform firePoint;

    [Header("Môi Trường, Va Chạm")]
    public LayerMask groundLayer;
    public Vector2 checkSize = new Vector2(0.3f, 0.15f);
    public Transform groundCheck;

    private bool isGrounded;
    private bool wasGroundedLastFrame;
    private float jumpCooldownTimer = 0f;

    [Header("Cấu Hình Leo Thang")]
    public LayerMask ladderLayer;
    public float climbSpeed = 5.0f;
    private bool isNearLadder;
    private bool isClimbing;
    private float defaultGravity;

    [Header("Inventory Management")]
    public int woodCount = 0;
    public GameObject interactionPrompt;
    public TMP_Text woodCountText;

    void Start()
    {
        MoveAction.Enable();
        if (JumpAction != null) JumpAction.Enable();
        if (ShootAction != null) ShootAction.Enable();
        if (SkillAction != null) SkillAction.Enable();

        rigidbody2d = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        currentHealth = maxHealth;
        defaultGravity = rigidbody2d.gravityScale;

        if (playerHealthSlider != null)
        {
            playerHealthSlider.maxValue = maxHealth;
            playerHealthSlider.value = currentHealth;
        }

        if (globalNotificationText != null) globalNotificationText.gameObject.SetActive(false);
        if (paperNotePanel != null) paperNotePanel.SetActive(false);

        UpdateGoldUI();
        UpdateWoodUI();

        wasGroundedLastFrame = true;
    }

    public void ShowPaperNote(string content)
    {
        if (paperNotePanel == null || paperNoteText == null)
        {
            Debug.LogError(" LỖI: Thiếu liên kết ô UI trên Inspector của Player!");
            return;
        }

        if (paperNotePanel != null && paperNoteText != null)
        {
            paperNoteText.text = content;
            paperNotePanel.SetActive(true);
            isReading = true;
            justOpenedNote = true;
            HideInteractionPrompt();

            rigidbody2d.linearVelocity = new Vector2(0, rigidbody2d.linearVelocity.y);
            animator.SetFloat("Speed", 0f);

            // MỞ RỘNG TIÊU CHUẨN: Hiện con trỏ chuột để người chơi có thể click nút X
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;

            Debug.Log(" HỆ THỐNG UI: Tờ giấy đã được lệnh SetActive(true) thành công!");
        }
    }

    // Hàm public này sẽ được nút dấu X gọi khi click chuột
    public void HidePaperNote()
    {
        if (paperNotePanel != null)
        {
            paperNotePanel.SetActive(false);
            isReading = false;

            // MỞ RỘNG TIÊU CHUẨN: Ẩn/khóa con trỏ chuột lại sau khi đóng để tiếp tục chơi game mượt mà
            // Nếu game của bạn không khóa chuột khi chơi, bạn có thể xóa 2 dòng dưới đây
            Cursor.visible = false;
            Cursor.lockState = CursorLockMode.Locked;

            Debug.Log(" HỆ THỐNG UI: Tờ giấy đã được đóng lại.");
        }
    }

    public void ShowGlobalNotification(string message, float duration = 2f)
    {
        if (globalNotificationText != null)
        {
            globalNotificationText.text = message;
            globalNotificationText.gameObject.SetActive(true);
            notificationTimer = duration;
        }
    }

    public void ShowInteractionPrompt(string message)
    {
        if (interactionPrompt != null)
        {
            interactionPrompt.SetActive(true);
            TMP_Text promptText = interactionPrompt.GetComponentInChildren<TMP_Text>();
            if (promptText != null) promptText.text = message;
        }
    }

    public void HideInteractionPrompt()
    {
        if (interactionPrompt != null)
        {
            interactionPrompt.SetActive(false);
        }
    }

    public void AddGold(int amount)
    {
        gold += amount;
        UpdateGoldUI();
    }

    void UpdateGoldUI()
    {
        if (goldText != null) goldText.text = " " + gold;
    }

    public void AddWood_Map3(int amount)
    {
        woodCount += amount;
        UpdateWoodUI();
    }

    void UpdateWoodUI()
    {
        if (woodCountText != null) woodCountText.text = " " + woodCount;
    }

    void Update()
    {
        if (isDead) return;

        if (isReading)
        {
            if (justOpenedNote)
            {
                justOpenedNote = false;
                return;
            }

            if (Keyboard.current != null && Keyboard.current.fKey.wasPressedThisFrame)
            {
                HidePaperNote();
            }
            return;
        }

        if (globalNotificationText != null && globalNotificationText.gameObject.activeSelf)
        {
            notificationTimer -= Time.deltaTime;
            if (notificationTimer <= 0) globalNotificationText.gameObject.SetActive(false);
        }

        move = MoveAction.ReadValue<Vector2>();

        if (Mathf.Abs(move.x) > 0.01f && !isClimbing)
            animator.SetFloat("Speed", Mathf.Abs(move.x) * speed);
        else
            animator.SetFloat("Speed", 0f);

        wasGroundedLastFrame = isGrounded;

        if (jumpCooldownTimer > 0) { jumpCooldownTimer -= Time.deltaTime; isGrounded = false; }
        else { CheckGroundStatus(); }

        if (!wasGroundedLastFrame && isGrounded)
        {
            if (sfxAudioSource != null && landSoundClip != null) sfxAudioSource.PlayOneShot(landSoundClip);
        }

        animator.SetBool("isGrounded", isGrounded);

        if (!isClimbing)
        {
            float yVel = isGrounded ? 0f : rigidbody2d.linearVelocity.y;
            animator.SetFloat("yVelocity", Mathf.Abs(yVel) < 0.15f ? 0f : yVel);
        }

        if (isNearLadder && Mathf.Abs(move.y) > 0.1f) isClimbing = true;
        if (!isNearLadder) isClimbing = false;

        animator.SetBool("isClimbing", isClimbing);
        animator.SetFloat("climbVelocity", isClimbing ? Mathf.Abs(move.y) : 0f);

        bool jumpPressed = (JumpAction != null && JumpAction.WasPressedThisFrame());
        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame) jumpPressed = true;

        if (jumpPressed && (isGrounded || isClimbing))
        {
            isClimbing = false;
            rigidbody2d.linearVelocity = new Vector2(rigidbody2d.linearVelocity.x, jumpForce);
            isGrounded = false;
            jumpCooldownTimer = 0.12f;
        }

        if (spriteRenderer != null && !isClimbing)
        {
            if (move.x > 0.1f)
            {
                spriteRenderer.flipX = false;
                if (firePoint != null) firePoint.localPosition = new Vector3(Mathf.Abs(firePoint.localPosition.x), firePoint.localPosition.y, 0);
            }
            else if (move.x < -0.1f)
            {
                spriteRenderer.flipX = true;
                if (firePoint != null) firePoint.localPosition = new Vector3(-Mathf.Abs(firePoint.localPosition.x), firePoint.localPosition.y, 0);
            }
        }

        if (isInvincible)
        {
            damageCooldown -= Time.deltaTime;
            if (spriteRenderer != null) spriteRenderer.color = new Color(1f, 1f, 1f, Mathf.PingPong(Time.time * 8f, 1f) * 0.5f + 0.5f);
            if (damageCooldown < 0)
            {
                isInvincible = false;
                if (spriteRenderer != null) spriteRenderer.color = Color.white;
            }
        }

        bool shootPressed = (ShootAction != null && ShootAction.WasPressedThisFrame());
        if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame) shootPressed = true;
        if (shootPressed) Shoot(shootDamage);

        bool skillPressed = (SkillAction != null && SkillAction.WasPressedThisFrame());
        if (Keyboard.current != null && Keyboard.current.qKey.wasPressedThisFrame) skillPressed = true;
        if (skillPressed) UseSkill();
    }

    void FixedUpdate()
    {
        if (isDead || isReading) return;

        if (isClimbing)
        {
            rigidbody2d.gravityScale = 0f;
            rigidbody2d.linearVelocity = new Vector2(move.x * speed, move.y * climbSpeed);
        }
        else
        {
            rigidbody2d.gravityScale = defaultGravity;
            rigidbody2d.linearVelocity = new Vector2(move.x * speed, rigidbody2d.linearVelocity.y);
        }
    }

    void CheckGroundStatus()
    {
        if (groundCheck == null) return;
        Collider2D hit = Physics2D.OverlapBox(groundCheck.position, checkSize, 0f, groundLayer);
        isGrounded = hit != null;
    }

    void Shoot(int damage)
    {
        if (firePoint == null || projectilePrefab == null) return;

        if (sfxAudioSource != null && shootSoundClip != null) sfxAudioSource.PlayOneShot(shootSoundClip);

        GameObject projectileObject = Instantiate(projectilePrefab, firePoint.position, Quaternion.identity);
        ProjectileMap3 projectile = projectileObject.GetComponent<ProjectileMap3>();

        if (projectile != null)
        {
            Vector2 shootDir = spriteRenderer != null && spriteRenderer.flipX ? Vector2.left : Vector2.right;
            projectile.Launch(shootDir, 300, damage);
        }
        animator.SetTrigger("Shoot");
    }

    void UseSkill()
    {
        if (firePoint == null || projectilePrefab == null) return;

        if (sfxAudioSource != null && skillSoundClip != null) sfxAudioSource.PlayOneShot(skillSoundClip);
        animator.SetTrigger("Slash");
    }

    public void ExecuteSlashDamage()
    {
        if (firePoint == null || projectilePrefab == null) return;

        GameObject projectileObject = Instantiate(projectilePrefab, firePoint.position, Quaternion.identity);
        ProjectileMap3 projectile = projectileObject.GetComponent<ProjectileMap3>();

        if (projectile != null)
        {
            Vector2 shootDir = spriteRenderer != null && spriteRenderer.flipX ? Vector2.left : Vector2.right;
            projectile.Launch(shootDir, 300, skillDamage);
        }
    }

    public void ChangeHealth(int amount)
    {
        if (amount < 0)
        {
            if (isInvincible || isDead) return;
            isInvincible = true;
            damageCooldown = timeInvincible;
        }

        currentHealth = Mathf.Clamp(currentHealth + amount, 0, maxHealth);

        if (playerHealthSlider != null) playerHealthSlider.value = currentHealth;

        if (currentHealth <= 0 && !isDead) Die();
    }

    void Die()
    {
        isDead = true;

        if (sfxAudioSource != null && deathSoundClip != null) sfxAudioSource.PlayOneShot(deathSoundClip);

        animator.SetTrigger("Death");
        rigidbody2d.linearVelocity = Vector2.zero;

        if (GameManager_Map3.Instance != null) GameManager_Map3.Instance.TriggerDefeat_Map3();
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (((1 << collision.gameObject.layer) & ladderLayer) != 0) isNearLadder = true;
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (((1 << collision.gameObject.layer) & ladderLayer) != 0) isNearLadder = false;
    }
}