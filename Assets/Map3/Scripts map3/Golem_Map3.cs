using UnityEngine;
using UnityEngine.UI;

public class Golem_Map3 : MonoBehaviour
{
    [Header("Chỉ số cơ bản")]
    public int maxHealth = 200;
    private int currentHealth;
    public int damage = 30;
    public int goldDrop = 10;
    public float speed = 3.0f;
    public float fleeSpeed = 4.5f;

    [Header("Cấu Hình Phân Loại Quái")]
    public bool isBoss_Map3 = false;

    [Header("UI Máu")]
    public Slider healthSlider;

    [Header("AI & Tầm nhìn")]
    public float chaseRange = 45.0f;
    public float attackRange = 1.5f;
    public float attackCooldown = 2.0f;
    public float fireFearRadius = 8.0f;

    [Header("Hệ Thống Âm Thanh Kẻ Địch")]
    public AudioSource sfxAudioSource;
    public AudioClip attackSoundClip;
    public AudioClip bossDeathSoundClip;

    [Header("Vật lý & Môi trường")]
    public Transform player;
    public LayerMask groundLayer;
    public Transform groundCheck;
    public Vector2 groundCheckSize = new Vector2(0.5f, 0.2f);

    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private FirePitManager_Map3[] allFirePits;

    private bool isDead = false;
    private bool isGrounded = false;
    private float lastAttackTime = 0f;
    private float patrolDirection = 1f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        currentHealth = maxHealth;
        ResetBossHealthUI_Map3();

        // [ĐÃ FIX CẢNH BÁO VÀNG 1 & 2]: Cập nhật API Unity 6, loại bỏ FindObjectsSortMode
        allFirePits = UnityEngine.Object.FindObjectsByType<FirePitManager_Map3>(FindObjectsInactive.Exclude);

        if (player == null)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p != null) player = p.transform;
        }
    }

    public void ResetBossHealthUI_Map3()
    {
        if (healthSlider != null)
        {
            healthSlider.maxValue = maxHealth;
            healthSlider.value = currentHealth;
        }
    }

    void Update()
    {
        if (isDead) return;

        CheckGrounded();
        UpdateAnimations();

        if (!isBoss_Map3)
        {
            Transform nearestActiveFire = GetNearestActiveFire();
            if (nearestActiveFire != null)
            {
                float distToFire = Vector2.Distance(transform.position, nearestActiveFire.position);
                if (distToFire <= fireFearRadius)
                {
                    FleeFrom(nearestActiveFire.position);
                    return;
                }
            }
        }

        if (player == null) return;
        PlayerControllerMap3 pc = player.GetComponent<PlayerControllerMap3>();

        if (pc != null && pc.isDead)
        {
            Patrol();
            return;
        }

        float distToPlayer = Vector2.Distance(transform.position, player.position);
        float xDistance = Mathf.Abs(player.position.x - transform.position.x);

        if (distToPlayer <= chaseRange)
        {
            if (xDistance > 0.8f && distToPlayer > attackRange)
            {
                if (isBoss_Map3 || CanSafelyChasePlayer())
                {
                    ChasePlayer();
                }
                else
                {
                    StopAndFacePlayer();
                }
            }
            else
            {
                StopMoving();
                if (distToPlayer <= attackRange)
                {
                    AttackPlayer();
                }
            }
        }
        else
        {
            Patrol();
        }
    }

    bool CanSafelyChasePlayer()
    {
        float directionX = Mathf.Sign(player.position.x - transform.position.x);
        Vector2 predictedPos = new Vector2(transform.position.x + directionX * 0.5f, transform.position.y);

        foreach (var fire in allFirePits)
        {
            if (fire != null && fire.currentFireTime > 0)
            {
                if (Vector2.Distance(predictedPos, fire.transform.position) <= fireFearRadius)
                {
                    return false;
                }
            }
        }
        return true;
    }

    void Patrol()
    {
        rb.linearVelocity = new Vector2(patrolDirection * (speed * 0.5f), rb.linearVelocity.y);
        spriteRenderer.flipX = (patrolDirection < 0);

        if (Mathf.Abs(rb.linearVelocity.x) < 0.05f && isGrounded)
        {
            patrolDirection *= -1;
        }
    }

    Transform GetNearestActiveFire()
    {
        Transform nearest = null;
        float minDistance = float.MaxValue;

        foreach (var fire in allFirePits)
        {
            if (fire != null && fire.currentFireTime > 0)
            {
                float dist = Vector2.Distance(transform.position, fire.transform.position);
                if (dist < minDistance)
                {
                    minDistance = dist;
                    nearest = fire.transform;
                }
            }
        }
        return nearest;
    }

    void FleeFrom(Vector2 threatPosition)
    {
        float directionX = Mathf.Sign(transform.position.x - threatPosition.x);
        if (transform.position.x == threatPosition.x) directionX = 1f;

        rb.linearVelocity = new Vector2(directionX * fleeSpeed, rb.linearVelocity.y);
        spriteRenderer.flipX = (directionX < 0);
    }

    void ChasePlayer()
    {
        float directionX = Mathf.Sign(player.position.x - transform.position.x);
        rb.linearVelocity = new Vector2(directionX * speed, rb.linearVelocity.y);
        spriteRenderer.flipX = (directionX < 0);
    }

    void StopMoving()
    {
        rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
    }

    void StopAndFacePlayer()
    {
        StopMoving();
        if (player != null)
        {
            spriteRenderer.flipX = (player.position.x < transform.position.x);
        }
    }

    void AttackPlayer()
    {
        if (Time.time >= lastAttackTime + attackCooldown)
        {
            animator.SetTrigger("Shoot");

            if (sfxAudioSource != null && attackSoundClip != null)
            {
                sfxAudioSource.PlayOneShot(attackSoundClip);
            }

            lastAttackTime = Time.time;
        }
    }

    public void AnimationEvent_DealDamage()
    {
        if (isDead || player == null) return;

        PlayerControllerMap3 pc = player.GetComponent<PlayerControllerMap3>();
        if (pc != null && !pc.isDead)
        {
            float distToPlayer = Vector2.Distance(transform.position, player.position);
            if (distToPlayer <= attackRange + 0.5f)
            {
                pc.ChangeHealth(-damage);
            }
        }
    }

    void CheckGrounded()
    {
        if (groundCheck != null)
        {
            isGrounded = Physics2D.OverlapBox(groundCheck.position, groundCheckSize, 0f, groundLayer);
        }
    }

    void UpdateAnimations()
    {
        bool movingHorizontally = Mathf.Abs(rb.linearVelocity.x) > 0.1f;
        animator.SetBool("isWalking", movingHorizontally && isGrounded);
        animator.SetBool("isFalling", !isGrounded && rb.linearVelocity.y < -0.1f);
    }

    public void TakeDamage(int damageTaken)
    {
        if (isDead) return;

        currentHealth -= damageTaken;

        if (healthSlider != null)
        {
            healthSlider.value = currentHealth;
        }

        if (currentHealth <= 0) Die();
    }

    void Die()
    {
        isDead = true;
        rb.linearVelocity = Vector2.zero;
        rb.gravityScale = 0;
        GetComponent<Collider2D>().enabled = false;

        if (healthSlider != null && !isBoss_Map3) healthSlider.gameObject.SetActive(false);

        animator.SetTrigger("Death");

        PlayerControllerMap3 pc = player.GetComponent<PlayerControllerMap3>();
        if (pc != null)
        {
            pc.AddGold(goldDrop);
            pc.monstersKilledCount_Map3++;
        }

        if (isBoss_Map3)
        {
            if (sfxAudioSource != null && bossDeathSoundClip != null)
            {
                sfxAudioSource.PlayOneShot(bossDeathSoundClip);
            }

            // [ĐÃ FIX CẢNH BÁO VÀNG 3]: Đổi từ FindFirstObjectByType sang FindAnyObjectByType theo chuẩn mới
            TeleportPortal_Map3 portal = UnityEngine.Object.FindAnyObjectByType<TeleportPortal_Map3>(FindObjectsInactive.Exclude);
            if (portal != null)
            {
                portal.SetFinishedState_Map3();
            }

            if (GameManager_Map3.Instance != null)
            {
                GameManager_Map3.Instance.TriggerVictory_Map3();
            }
        }

        Destroy(gameObject, 3.0f);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, chaseRange);
        Gizmos.color = new Color(1f, 0.5f, 0f);
        Gizmos.DrawWireSphere(transform.position, fireFearRadius);
        if (groundCheck != null)
        {
            Gizmos.color = Color.blue;
            Gizmos.DrawWireCube(groundCheck.position, groundCheckSize);
        }
    }
}