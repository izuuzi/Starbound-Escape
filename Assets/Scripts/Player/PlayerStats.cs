using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    [Header("Base Stats")]
    public float baseMaxHealth = 100f; 
    public float baseMoveSpeed = 8f;
    public float baseJumpForce = 12f;
    public int baseMaxJumps = 1; 
    public float baseSwordDamage = 20f; 
    public float baseBulletDamage = 30f; 
    public float baseRegenRate = 1f; 
    public int baseMaxAmmo = 5;

    // Các thuộc tính có nhân chỉ số từ cộng dồn vật phẩm (Inventory)
    // Qua mỗi màn +15 máu tối đa; little_nova: +10 + 2 * (số màn đã qua + 1) mỗi stack
    public float MaxHealth
    {
        get
        {
            int levelsCompleted = GameManager.Instance != null ? GameManager.Instance.levelsCompletedCount : 0;
            float stageBonusHp = 15f * levelsCompleted;
            float hpPerStack = 10f + 2f * (levelsCompleted + 1);
            return baseMaxHealth + stageBonusHp + hpPerStack * GetItemStack("little_nova");
        }
    }
    
    // runway_drive (15% * S), stellar_flower (6.5% * S)
    public float MoveSpeed => baseMoveSpeed * (1f + 0.15f * GetItemStack("runway_drive") + 0.065f * GetItemStack("stellar_flower"));
    
    public float JumpForce => baseJumpForce;
    
    // flying_fantastica: +1 * S (tối đa 3 stack)
    public int MaxJumps => baseMaxJumps + Mathf.Min(3, GetItemStack("flying_fantastica"));

    // stellar_flower: Tăng số lượng đạn tối đa thêm 1 mỗi stack (cộng dồn tối đa 2 lần)
    public int MaxAmmo => baseMaxAmmo + Mathf.Min(2, GetItemStack("stellar_flower"));

    // star_piece: Giảm thời gian reload đạn 10% mỗi stack (tối đa 40%)
    public float ReloadTimeMultiplier => 1f - Mathf.Min(0.40f, 0.10f * GetItemStack("star_piece"));

    // Qua mỗi màn +5 sát thương; light_seeker: +10 sát thương mỗi stack
    private float FlatDamageBonus
    {
        get
        {
            int levelsCompleted = GameManager.Instance != null ? GameManager.Instance.levelsCompletedCount : 0;
            return 5f * levelsCompleted + 10f * GetItemStack("light_seeker");
        }
    }

    public float SwordDamage => baseSwordDamage + FlatDamageBonus;
    public float BulletDamage => baseBulletDamage + FlatDamageBonus;

    // Tốc độ đánh cơ bản
    public float AttackSpeedMultiplier => 1f;

    // Lượng hồi máu mỗi giây: kiseki (+2 * S)
    public float RegenRate => baseRegenRate + 2f * GetItemStack("kiseki");

    public float CurrentHealth => playerController != null ? playerController.Health : baseMaxHealth;

    [Header("Economy System")]
    public int gold = 50; // Biến gold công khai chứa số vàng hiện tại của Player

    public int Money => gold;

    private PlayerInventory inventory;
    private PlayerController playerController;

    private void Awake()
    {
        inventory = GetComponent<PlayerInventory>();
        playerController = GetComponent<PlayerController>();
    }

    public int GetItemStack(string id)
    {
        return inventory != null ? inventory.GetItemStack(id) : 0;
    }

    /// <summary>
    /// Hàm cập nhật chỉ số của Player. Vì các chỉ số được tính toán động,
    /// hàm này chủ yếu thực hiện logging và đồng bộ hóa trạng thái.
    /// </summary>
    public void UpdateStats()
    {
        if (playerController != null)
        {
            playerController.SyncStatsFromStats();
        }
        Debug.Log($"[PlayerStats] Đã cập nhật chỉ số mới: MaxHealth={MaxHealth}, MoveSpeed={MoveSpeed}, MaxJumps={MaxJumps}, MaxAmmo={MaxAmmo}, AttackSpeed={AttackSpeedMultiplier}, Regen={RegenRate}");
    }

    public void AddMoney(int amount)
    {
        gold += amount;
        Debug.Log($"[Economy] Nhận được +{amount} vàng. Tiền hiện có: {gold}");

        if (amount > 0 && GameManager.Instance != null)
        {
            GameManager.Instance.totalGoldCollected += amount;
        }

        // Cập nhật giao diện tiền xu khi được cộng tiền
        if (UIManager.Instance != null)
        {
            UIManager.Instance.UpdatePlayerGold(gold);
        }
    }

    public bool SpendMoney(int amount)
    {
        if (gold >= amount)
        {
            gold -= amount;
            Debug.Log($"[Economy] Tiêu tốn -{amount} vàng. Tiền hiện có: {gold}");

            // Cập nhật giao diện tiền xu khi bị trừ tiền
            if (UIManager.Instance != null)
            {
                UIManager.Instance.UpdatePlayerGold(gold);
            }
            return true;
        }
        return false;
    }

    private void Start()
    {
        // Cập nhật giao diện tiền xu khi bắt đầu game
        if (UIManager.Instance != null)
        {
            UIManager.Instance.UpdatePlayerGold(gold);
        }
    }

    public void ChangeHp(float amount)
    {
        if (playerController != null)
        {
            playerController.ChangeHealth(Mathf.RoundToInt(amount));
        }
    }

    // =================================================================
    // LOGIC TÍNH TOÁN SÁT THƯƠNG ĐÒN ĐÁNH & CHÍ MẠNG (DAMAGE & CRIT)
    // =================================================================

    /// <summary>
    /// Tính tỷ lệ chí mạng thực tế của Player
    /// </summary>
    public float GetCriticalChance()
    {
        float critChance = 0f;

        // pure_heart: Tăng tỷ lệ chí mạng thêm (5 + 2.5 * (S - 1))%
        int sPureHeart = GetItemStack("pure_heart");
        if (sPureHeart > 0)
        {
            critChance += 5f + 2.5f * (sPureHeart - 1);
        }

        // magic_sharp: Đòn đánh có tỷ lệ chí mạng tăng thêm 10% * S
        int sMagicSharp = GetItemStack("magic_sharp");
        if (sMagicSharp > 0)
        {
            critChance += 10f * sMagicSharp;
        }

        return critChance;
    }

    /// <summary>
    /// Tính toán sát thương đòn đánh sau khi cộng dồn các hiệu ứng của vật phẩm (Overload mặc định sử dụng SwordDamage)
    /// </summary>
    public (float damage, bool isCrit) CalculateAttackDamage(bool isEnemyFullHP, bool isBoss, bool applyOnCritEffects = true)
    {
        return CalculateAttackDamage(SwordDamage, isEnemyFullHP, isBoss, applyOnCritEffects);
    }

    /// <summary>
    /// Tính toán sát thương đòn đánh chi tiết với đầu vào rawDamage
    /// </summary>
    public (float damage, bool isCrit) CalculateAttackDamage(float rawDamage, bool isEnemyFullHP, bool isBoss, bool applyOnCritEffects = true)
    {
        bool isCrit = false;
        float finalDamage = rawDamage;

        // 1. Kiểm tra Chí mạng (Magic Sharp + Pure Heart)
        float critChance = GetCriticalChance();
        if (Random.Range(0f, 100f) < critChance)
        {
            isCrit = true;
            
            // Sát thương chí mạng mặc định x2 (magic_sharp nhân x2)
            float critMultiplier = 2f;

            // increase_beat: Nếu chí mạng, sát thương cộng thêm 100% * S
            int sIncreaseBeat = GetItemStack("increase_beat");
            critMultiplier += 1f * sIncreaseBeat;

            finalDamage *= critMultiplier;

            // pure_heart: Khi chí mạng, gọi hàm hồi 8 máu (+2 máu từ stack 2) cho Player (chỉ khi đánh trúng thực tế)
            if (applyOnCritEffects)
            {
                int sPureHeart = GetItemStack("pure_heart");
                if (sPureHeart > 0 && playerController != null)
                {
                    int healAmount = 8 + 2 * (sPureHeart - 1);
                    playerController.ChangeHealth(healAmount);
                }
            }
        }

        // 2. ephemeral: Tăng sát thương thêm 20% * S
        int sEphemeral = GetItemStack("ephemeral");
        if (sEphemeral > 0)
        {
            finalDamage *= (1f + 0.20f * sEphemeral);
        }

        // 3. overflow: Nếu kẻ địch đầy máu, sát thương nhân thêm: 50% + 20% * (S - 1)
        int sOverflow = GetItemStack("overflow");
        if (sOverflow > 0 && isEnemyFullHP)
        {
            finalDamage *= (1.5f + 0.2f * (sOverflow - 1));
        }

        // 4. light_seeker: Nếu kẻ địch là Boss, sát thương nhân thêm: 20% * S
        int sLightSeeker = GetItemStack("light_seeker");
        if (sLightSeeker > 0 && isBoss)
        {
            finalDamage *= (1f + 0.2f * sLightSeeker);
        }

        // 5. beautiful_trick: Tăng sát thương tuyến tính dựa trên vàng (gold) của Player: Mathf.Min(40f, (gold / 700f) * 40f) %
        float goldBonusDamagePercent = Mathf.Min(40f, (gold / 700f) * 40f);
        finalDamage *= (1f + goldBonusDamagePercent / 100f);

        return (finalDamage, isCrit);
    }
}