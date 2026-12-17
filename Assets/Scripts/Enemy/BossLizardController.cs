using UnityEngine;

public class BossLizardController : BossController
{
    [Header("Slash Settings")]
    public string shootTrigger = "Shoot";
    public float attackCooldown = 2.0f;
    public float attackDamage = 30f;
    public float attackRange = 3.0f;

    [Header("Teleport Settings")]
    public float maxTeleportDistance = 15f; // Khoảng cách xa bao nhiêu thì dịch chuyển
    public float teleportOffset = 2f;      // Vị trí xuất hiện gần Player

    [Header("Attack References")]
    [SerializeField] private Transform attackPoint;
    [SerializeField] private float attackRadius = 1.5f;
    [SerializeField] private LayerMask playerLayer;

    [Header("Aura Damage Settings")]
    public float touchDamage = 10f;
    public float damageInterval = 1f;
    private float lastDamageTime;
    private float attackTimer;
    private Collider2D bossCollider;

    protected override void Awake()
    {
        base.Awake();
        bossCollider = GetComponent<Collider2D>();
        float dmgScale = (bossDamage > 0) ? ((float)damageAmount / bossDamage) : 1f;
        attackDamage *= dmgScale;
        touchDamage *= dmgScale;
    }

    protected override void Start()
    {
        base.Start();
        rb.freezeRotation = true;
        rb.bodyType = RigidbodyType2D.Dynamic;
        attackTimer = attackCooldown;
        if (playerLayer == 0) playerLayer = LayerMask.GetMask("Player");
    }

    void Update()
    {
        if (isDead || player == null || currentState == BossState.Spawning) return;

        if (knockbackTimer > 0f)
        {
            knockbackTimer -= Time.deltaTime;
            return;
        }

        // Sát thương chạm (dùng OverlapBox thay vì va chạm cứng vì Boss và Player tách layer vật lý)
        HandleTouchAuraDamage();

        // Nếu đang chém thì khóa mọi logic di chuyển (kèm giải cứu nếu kẹt event)
        if (currentState == BossState.UsingSkill) 
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            if (Time.time - skillStartTime > 4.5f)
            {
                currentState = BossState.Idle;
            }
            return;
        }

        float dist = Vector2.Distance(transform.position, player.position);

        // 1. LOGIC TELEPORT: Nếu Player chạy quá xa
        if (dist > maxTeleportDistance)
        {
            TeleportToPlayer();
            return;
        }

        // 2. LOGIC AI (VỚI VÙNG ĐỆM CHỐNG NHẤP NHÁY)
        attackTimer += Time.deltaTime;
        LookAtPlayer();

        if (dist <= attackRange && attackTimer >= attackCooldown)
        {
            TriggerAttack();
        }
        else
        {
            // Sử dụng vùng đệm 0.5f để tránh việc chuyển đổi Idle/Moving liên tục
            if (dist > attackRange + 0.5f)
                UpdateState(BossState.Moving);
            else if (dist < attackRange)
                UpdateState(BossState.Idle);
        }
    }

    private void TeleportToPlayer()
    {
        // Tính toán vị trí xuất hiện: phía trước hoặc phía sau player
        float direction = (player.position.x - transform.position.x) > 0 ? 1f : -1f;
        Vector2 targetPos = new Vector2(player.position.x - (direction * teleportOffset), player.position.y);
        
        transform.position = targetPos;
        rb.linearVelocity = Vector2.zero; // Reset vận tốc sau khi dịch chuyển
        
        UpdateState(BossState.Idle);
        Debug.Log("Boss đã dịch chuyển đến gần Player!");
    }

    private void UpdateState(BossState newState)
    {
        if (currentState == newState) return;
        currentState = newState;
        
        if (anim != null)
        {
            anim.SetBool("isWalking", currentState == BossState.Moving);
        }
    }

    protected override void FixedUpdate()
    {
        base.FixedUpdate();
        if (isDead) return;
        if (currentState == BossState.Moving && player != null)
        {
            float direction = (player.position.x - transform.position.x) > 0 ? 1f : -1f;
            rb.linearVelocity = new Vector2(direction * moveSpeed * speedMultiplier, rb.linearVelocity.y);
        }
    }

    private void TriggerAttack()
    {
        currentState = BossState.UsingSkill;
        skillStartTime = Time.time;
        attackTimer = 0;
        rb.linearVelocity = Vector2.zero;
        if (anim != null) anim.SetTrigger(shootTrigger);
        PlayAttackSound();
    }

    public void ExecuteDamage()
    {
        if (isDead || attackPoint == null) return;
        Collider2D hit = Physics2D.OverlapCircle(attackPoint.position, attackRadius, playerLayer);
        if (hit != null)
        {
            PlayerController pc = hit.GetComponent<PlayerController>() ?? hit.GetComponentInParent<PlayerController>();
            pc?.ChangeHealth(-(int)attackDamage);
        }
    }

    public void OnShootFinished()
    {
        if (!isDead) currentState = BossState.Idle;
    }

    private void HandleTouchAuraDamage()
    {
        if (bossCollider == null || Time.time - lastDamageTime < damageInterval) return;

        Collider2D hit = Physics2D.OverlapBox(bossCollider.bounds.center, bossCollider.bounds.size, 0f, playerLayer);
        if (hit != null)
        {
            PlayerController pc = hit.GetComponent<PlayerController>() ?? hit.GetComponentInParent<PlayerController>();
            if (pc != null && !pc.isDead)
            {
                pc.ChangeHealth(-(int)touchDamage);
                lastDamageTime = Time.time;
            }
        }
    }

    protected override void PlayDeathAnimation()
    {
        currentState = BossState.Dead;
        if (anim != null)
        {
            anim.SetBool("isWalking", false);
            anim.ResetTrigger(deathTriggerName);
            anim.SetTrigger(deathTriggerName);
            anim.Play(deathStateName, -1, 0f);
        }
        this.enabled = false;
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (isDead) return;
        if (collision.gameObject.CompareTag("Player"))
        {
            if (Time.time - lastDamageTime >= damageInterval)
            {
                PlayerController pc = collision.gameObject.GetComponent<PlayerController>() ?? collision.gameObject.GetComponentInParent<PlayerController>();
                pc?.ChangeHealth(-(int)touchDamage);
                lastDamageTime = Time.time;
            }
        }
    }
}